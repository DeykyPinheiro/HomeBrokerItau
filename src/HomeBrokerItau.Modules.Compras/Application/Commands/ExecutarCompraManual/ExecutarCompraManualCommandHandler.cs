using MediatR;
using Microsoft.Extensions.Logging;
using HomeBrokerItau.Modules.Compras.Application.DTOs;
using HomeBrokerItau.Modules.Compras.Domain.Repositories;
using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Compras.Application.Commands.ExecutarCompraManual;

public class ExecutarCompraManualCommandHandler
    : IRequestHandler<ExecutarCompraManualCommand, Result<ExecucaoManualResponseDto>>
{
    private readonly IMediator _mediator;
    private readonly ICompraProgramadaRepository _compraRepository;
    private readonly ILogger<ExecutarCompraManualCommandHandler> _logger;

    public ExecutarCompraManualCommandHandler(
        IMediator mediator,
        ICompraProgramadaRepository compraRepository,
        ILogger<ExecutarCompraManualCommandHandler> logger)
    {
        _mediator = mediator;
        _compraRepository = compraRepository;
        _logger = logger;
    }

    public async Task<Result<ExecucaoManualResponseDto>> Handle(
        ExecutarCompraManualCommand request,
        CancellationToken cancellationToken)
    {
        var execucaoId = Guid.NewGuid();
        var dataReferencia = request.DataReferencia?.Date ?? DateTime.Now.Date;

        _logger.LogWarning(
            "EXECUÇÃO MANUAL INICIADA - Data: {DataReferencia}, IP: {IpOrigem}",
            dataReferencia, request.IpOrigem);

        try
        {
            // Verificar idempotência (já executou nesta data?)
            var jaExecutou = await _compraRepository.ExisteExecucaoParaDataAsync(dataReferencia, cancellationToken);
            if (jaExecutou)
            {
                _logger.LogWarning(
                    "EXECUÇÃO MANUAL BLOQUEADA - Já existe execução para a data {DataReferencia}",
                    dataReferencia);

                var responseJaExecutado = new ExecucaoManualResponseDto
                {
                    ExecucaoId = execucaoId,
                    DataReferencia = dataReferencia,
                    DataExecucao = DateTime.Now,
                    TipoExecucao = "MANUAL",
                    TotalClientes = 0,
                    ValorTotalConsolidado = 0,
                    QuantidadeAtivosComprados = 0,
                    TickersComprados = Array.Empty<string>(),
                    Status = "JA_EXECUTADO",
                    Mensagem = $"Já existe execução para a data {dataReferencia:yyyy-MM-dd}"
                };

                return Result<ExecucaoManualResponseDto>.Success(responseJaExecutado);
            }

            // Chamar ExecutarCompraProgramadaCommand via mediator
            var command = new ExecutarCompraProgramadaCommand
            {
                DataReferencia = dataReferencia,
                CorrelationId = execucaoId.ToString()
            };

            var resultado = await _mediator.Send(command, cancellationToken);

            if (resultado.IsFailure)
            {
                var erro = string.Join(", ", resultado.Errors);
                _logger.LogError(
                    "EXECUÇÃO MANUAL FALHOU - Data: {DataReferencia}, Erro: {Erro}",
                    dataReferencia, erro);

                var responseErro = new ExecucaoManualResponseDto
                {
                    ExecucaoId = execucaoId,
                    DataReferencia = dataReferencia,
                    DataExecucao = DateTime.Now,
                    TipoExecucao = "MANUAL",
                    TotalClientes = 0,
                    ValorTotalConsolidado = 0,
                    QuantidadeAtivosComprados = 0,
                    TickersComprados = Array.Empty<string>(),
                    Status = "ERRO",
                    Mensagem = erro
                };

                return Result<ExecucaoManualResponseDto>.Success(responseErro);
            }

            var valor = resultado.Value;
            var tickers = new List<string>();

            _logger.LogWarning(
                "EXECUÇÃO MANUAL CONCLUÍDA - Data: {DataReferencia}, Clientes: {TotalClientes}, Valor: {ValorTotal:C}",
                dataReferencia, valor?.TotalClientes ?? 0, valor?.ValorTotalConsolidado ?? 0);

            var response = new ExecucaoManualResponseDto
            {
                ExecucaoId = execucaoId,
                DataReferencia = dataReferencia,
                DataExecucao = DateTime.Now,
                TipoExecucao = "MANUAL",
                TotalClientes = valor?.TotalClientes ?? 0,
                ValorTotalConsolidado = valor?.ValorTotalConsolidado ?? 0,
                QuantidadeAtivosComprados = valor?.TotalAtivosDistribuidos ?? 0,
                TickersComprados = tickers.AsReadOnly(),
                Status = "SUCESSO",
                Mensagem = valor?.TotalClientes == 0
                    ? "Nenhum cliente ativo encontrado para processar"
                    : $"Execução concluída com sucesso. {valor?.TotalClientes} clientes processados."
            };

            return Result<ExecucaoManualResponseDto>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "EXECUÇÃO MANUAL FALHOU - Data: {DataReferencia}, Erro: {Erro}",
                dataReferencia, ex.Message);

            throw;
        }
    }
}
