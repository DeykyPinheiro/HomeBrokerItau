using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using HomeBrokerItau.Modules.Compras.Domain.Repositories;
using HomeBrokerItau.Modules.Compras.Domain.Enums;
using HomeBrokerItau.Modules.Compras.Domain.Services;
using HomeBrokerItau.Modules.Compras.Application.Services;
using HomeBrokerItau.Modules.Compras.Application.DTOs;
using HomeBrokerItau.Modules.Cestas.Application.Interfaces;
using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Shared.Domain;

namespace HomeBrokerItau.Modules.Compras.Application.Commands;

public class ExecutarCompraProgramadaCommandHandler : IRequestHandler<ExecutarCompraProgramadaCommand, Result<ExecucaoCompraResult>>
{
    private readonly ICompraProgramadaRepository _compraRepository;
    private readonly ICompraConsolidadoraService _consolidadoraService;
    private readonly ICalculadoraProporcaoService _calculadoraProporcaoService;
    private readonly ICalculadoraQuantidadeService _calculadoraQuantidadeService;
    private readonly IDistribuidorProporcionalService _distribuidorProporcionalService;
    private readonly IDistribuidorCustodiaService _distribuidorCustodiaService;
    private readonly IExecutorCompraService _executorCompraService;
    private readonly ICestaRepository _cestaRepository;
    private readonly ILogger<ExecutarCompraProgramadaCommandHandler> _logger;

    public ExecutarCompraProgramadaCommandHandler(
        ICompraProgramadaRepository compraRepository,
        ICompraConsolidadoraService consolidadoraService,
        ICalculadoraProporcaoService calculadoraProporcaoService,
        ICalculadoraQuantidadeService calculadoraQuantidadeService,
        IDistribuidorProporcionalService distribuidorProporcionalService,
        IDistribuidorCustodiaService distribuidorCustodiaService,
        IExecutorCompraService executorCompraService,
        ICestaRepository cestaRepository,
        ILogger<ExecutarCompraProgramadaCommandHandler> logger)
    {
        _compraRepository = compraRepository;
        _consolidadoraService = consolidadoraService;
        _calculadoraProporcaoService = calculadoraProporcaoService;
        _calculadoraQuantidadeService = calculadoraQuantidadeService;
        _distribuidorProporcionalService = distribuidorProporcionalService;
        _distribuidorCustodiaService = distribuidorCustodiaService;
        _executorCompraService = executorCompraService;
        _cestaRepository = cestaRepository;
        _logger = logger;
    }

    public async Task<Result<ExecucaoCompraResult>> Handle(ExecutarCompraProgramadaCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "[CorrelationId: {CorrelationId}] Iniciando execução de compra programada para {DataReferencia}",
            request.CorrelationId, request.DataReferencia);

        // 1. Verificar idempotência (já executou hoje?)
        var jaExecutouHoje = await _compraRepository.ExisteExecucaoParaDataAsync(request.DataReferencia, cancellationToken);
        if (jaExecutouHoje)
        {
            _logger.LogWarning(
                "[CorrelationId: {CorrelationId}] Compra programada já executada hoje. Ignorando.",
                request.CorrelationId);

            return Result<ExecucaoCompraResult>.Success(new ExecucaoCompraResult
            {
                TotalClientes = 0,
                DataExecucao = DateTime.Now,
                Sucesso = true
            });
        }

        // 2. Chamar ICompraConsolidadoraService.AgruparClientesAsync (RN-024, RN-025, RN-026)
        var agrupamento = await _consolidadoraService.AgruparClientesAsync(request.DataReferencia, cancellationToken);

        if (agrupamento.TotalClientes == 0)
        {
            _logger.LogWarning(
                "[CorrelationId: {CorrelationId}] Nenhum cliente ativo encontrado para processar.",
                request.CorrelationId);

            await _compraRepository.RegistrarExecucaoAsync(request.DataReferencia, request.CorrelationId, cancellationToken);

            return Result<ExecucaoCompraResult>.Success(new ExecucaoCompraResult
            {
                TotalClientes = 0,
                DataExecucao = DateTime.Now,
                Sucesso = true
            });
        }

        _logger.LogInformation("Total de clientes ativos: {TotalClientes}", agrupamento.TotalClientes);
        _logger.LogInformation("Valor total consolidado: {ValorTotal:C}", agrupamento.ValorTotalConsolidado);

        // 3. Buscar cesta ativa atual
        var cestaAtiva = await _cestaRepository.ObterCestaAtivaAsync(cancellationToken);

        if (cestaAtiva == null)
        {
            _logger.LogError(
                "[CorrelationId: {CorrelationId}] Nenhuma cesta ativa encontrada.",
                request.CorrelationId);

            return Result<ExecucaoCompraResult>.Failure(new[] { "Nenhuma cesta ativa encontrada" });
        }

        _logger.LogInformation("Cesta ativa: {CestaId} com {QuantidadeAtivos} ativos", cestaAtiva.Id, cestaAtiva.Ativos.Count);

        // 4. Calcular consolidação por ativo (percentuais da cesta)
        var consolidacao = await _consolidadoraService.ConsolidarCompraAsync(agrupamento, cestaAtiva.Id, cancellationToken);

        // 5. Calcular proporções (RN-034, RN-035)
        var proporcoes = _calculadoraProporcaoService.CalcularProporcoes(agrupamento.Clientes);

        _logger.LogInformation("Proporções calculadas: {Proporcoes}",
            string.Join(", ", proporcoes.Select(p => $"{p.Nome}: {p.Percentual:F2}%")));

        // 6. Calcular quantidades por ativo (RN-027, RN-028, RN-029, RN-030)
        IReadOnlyCollection<QuantidadeAtivoDto> quantidades;
        try
        {
            quantidades = await _calculadoraQuantidadeService.CalcularQuantidadesAsync(consolidacao, cancellationToken);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(
                "[CorrelationId: {CorrelationId}] Erro ao calcular quantidades: {Erro}",
                request.CorrelationId, ex.Message);

            return Result<ExecucaoCompraResult>.Failure(new[] { ex.Message });
        }

        _logger.LogInformation("Quantidades calculadas para {QuantidadeAtivos} ativos", quantidades.Count);

        foreach (var q in quantidades)
        {
            _logger.LogInformation(
                "Ativo {Ticker}: QtdCalculada={QuantidadeCalculada}, SaldoMaster={SaldoMaster}, QtdFinal={QuantidadeFinalComprar}",
                q.Ticker, q.QuantidadeCalculada, q.SaldoMasterDisponivel, q.QuantidadeFinalComprar);
        }

        // 7. Executar compras na conta master usando IExecutorCompraService (RN-031, RN-032, RN-033)
        _logger.LogInformation("[CorrelationId: {CorrelationId}] Executando compras na conta master...", request.CorrelationId);
        
        var execucaoCompra = await _executorCompraService.ExecutarComprasAsync(
            consolidacao, 
            request.DataReferencia, 
            cancellationToken);

        _logger.LogInformation(
            "[CorrelationId: {CorrelationId}] Compras executadas. Total de ordens: {TotalOrdens}, Valor: {ValorTotal:C}",
            request.CorrelationId, execucaoCompra.Ordens.Count, execucaoCompra.ValorTotalExecutado);

        // 8. Calcular distribuição proporcional (RN-034, RN-035, RN-036, RN-037)
        var distribuicoes = _distribuidorProporcionalService.CalcularDistribuicao(proporcoes, quantidades);

        _logger.LogInformation("Distribuições calculadas: {TotalDistribuicoes} registros", distribuicoes.Count);

        foreach (var grupo in distribuicoes.GroupBy(d => d.Ticker))
        {
            var residuo = grupo.First().Residuo;
            _logger.LogInformation(
                "Distribuições para {Ticker}: {Count} clientes, Resíduo: {Residuo}",
                grupo.Key, grupo.Count(), residuo);
        }

        // 9. Distribuir ações para custódias filhotes (RN-038, RN-042)
        var resultadoDistribuicao = await _distribuidorCustodiaService.DistribuirAcoesAsync(
            distribuicoes, quantidades, cancellationToken);

        _logger.LogInformation(
            "Distribuição concluída. Ativos: {TotalAtivos}, Clientes: {TotalClientes}",
            resultadoDistribuicao.TotalAtivosDistribuidos,
            resultadoDistribuicao.TotalClientesAtendidos);

        foreach (var residuo in resultadoDistribuicao.Residuos)
        {
            _logger.LogInformation(
                "Resíduo mantido na master - {Ticker}: {Quantidade} ações",
                residuo.Ticker, residuo.Quantidade);
        }

        // 10. Persistir registro de execução
        await _compraRepository.RegistrarExecucaoAsync(request.DataReferencia, request.CorrelationId, cancellationToken);

        // 11. Publicar evento de execução concluída (implementação futura via MediatR ou Kafka)
        // await _mediator.Publish(new CompraProgramadaExecutadaEvent(...), cancellationToken);

        _logger.LogInformation(
            "[CorrelationId: {CorrelationId}] Execução concluída. Clientes processados: {TotalClientes}",
            request.CorrelationId, agrupamento.TotalClientes);

        // 12. Retornar resultado com métricas
        var resultado = new ExecucaoCompraResult
        {
            TotalClientes = agrupamento.TotalClientes,
            ValorTotalConsolidado = agrupamento.ValorTotalConsolidado,
            CestaId = cestaAtiva.Id,
            DataExecucao = DateTime.Now,
            Sucesso = true,
            TotalAtivosDistribuidos = resultadoDistribuicao.TotalAtivosDistribuidos,
            TotalResiduos = resultadoDistribuicao.Residuos.Sum(r => r.Quantidade),
            TotalOrdensExecutadas = execucaoCompra.Ordens.Count,
            ValorTotalExecutado = execucaoCompra.ValorTotalExecutado
        };

        return Result<ExecucaoCompraResult>.Success(resultado);
    }
}