using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using HomeBrokerItau.Modules.Compras.Domain.Repositories;
using HomeBrokerItau.Modules.Compras.Domain.Enums;
using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using HomeBrokerItau.Modules.Cestas.Domain.Entities;

namespace HomeBrokerItau.Modules.Compras.Application.Commands;

public class ExecutarCompraProgramadaCommandHandler : IRequestHandler<ExecutarCompraProgramadaCommand, Result<ExecucaoCompraResult>>
{
    private readonly ICompraProgramadaRepository _compraRepository;
    private readonly DbContext _dbContext;
    private readonly ILogger<ExecutarCompraProgramadaCommandHandler> _logger;

    public ExecutarCompraProgramadaCommandHandler(
        ICompraProgramadaRepository compraRepository,
        DbContext dbContext,
        ILogger<ExecutarCompraProgramadaCommandHandler> logger)
    {
        _compraRepository = compraRepository;
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<Result<ExecucaoCompraResult>> Handle(ExecutarCompraProgramadaCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "[CorrelationId: {CorrelationId}] Iniciando execução de compra programada para {DataReferencia}",
            request.CorrelationId, request.DataReferencia);

        // RN-023: Verificar idempotência - já executou hoje?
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

        // RN-024: Buscar apenas clientes ativos
        var clientesAtivos = await _dbContext.Set<Cliente>()
            .AsNoTracking()
            .Where(c => c.Status == Clientes.Domain.Enums.StatusCliente.Ativo)
            .ToListAsync(cancellationToken);

        if (!clientesAtivos.Any())
        {
            _logger.LogInformation(
                "[CorrelationId: {CorrelationId}] Nenhum cliente ativo encontrado para processar.",
                request.CorrelationId);

            return Result<ExecucaoCompraResult>.Success(new ExecucaoCompraResult
            {
                TotalClientes = 0,
                DataExecucao = DateTime.Now,
                Sucesso = true
            });
        }

        // Buscar cesta ativa
        var cestaAtiva = await _dbContext.Set<Cesta>()
            .AsNoTracking()
            .Include(c => c.Ativos)
            .FirstOrDefaultAsync(c => c.EstaAtiva, cancellationToken);

        if (cestaAtiva == null)
        {
            _logger.LogError(
                "[CorrelationId: {CorrelationId}] Nenhuma cesta ativa encontrada.",
                request.CorrelationId);

            return Result<ExecucaoCompraResult>.Failure(new[] { "Nenhuma cesta ativa encontrada" });
        }

        // Agrupar por cesta (preparação para Tarefa 2.2)
        var clientesPorCesta = clientesAtivos
            .GroupBy(c => c.Id) // Por enquanto, cada cliente com sua própria configuração
            .ToList();

        _logger.LogInformation(
            "[CorrelationId: {CorrelationId}] Processando {TotalClientes} clientes ativos com cesta {CestaId}",
            request.CorrelationId, clientesAtivos.Count, cestaAtiva.Id);

        // Registrar execução para garantir idempotência
        await _compraRepository.RegistrarExecucaoAsync(request.DataReferencia, request.CorrelationId, cancellationToken);

        var resultado = new ExecucaoCompraResult
        {
            TotalClientes = clientesAtivos.Count,
            DataExecucao = DateTime.Now,
            Sucesso = true
        };

        _logger.LogInformation(
            "[CorrelationId: {CorrelationId}] Execução concluída. Total de clientes processados: {TotalClientes}",
            request.CorrelationId, resultado.TotalClientes);

        return Result<ExecucaoCompraResult>.Success(resultado);
    }
}
