using HomeBrokerItau.Modules.Clientes.Contracts.Interfaces;
using HomeBrokerItau.Modules.Compras.Application.DTOs;
using HomeBrokerItau.Modules.Compras.Domain.Services;
using Microsoft.Extensions.Logging;

namespace HomeBrokerItau.Modules.Compras.Application.Services;

public class IrDedoDuroService : IIrDedoDuroService
{
    private readonly IClienteQueryRepository _clienteQueryRepository;
    private readonly ICalculadoraIrService _calculadoraIrService;
    private readonly ILogger<IrDedoDuroService> _logger;

    public IrDedoDuroService(
        IClienteQueryRepository clienteQueryRepository,
        ICalculadoraIrService calculadoraIrService,
        ILogger<IrDedoDuroService> logger)
    {
        _clienteQueryRepository = clienteQueryRepository;
        _calculadoraIrService = calculadoraIrService;
        _logger = logger;
    }

    public async Task ProcessarIrDistribuicaoAsync(
        long clienteId,
        string ticker,
        int quantidade,
        decimal precoUnitario,
        DateTime dataOperacao,
        CancellationToken cancellationToken)
    {
        var valorOperacao = quantidade * precoUnitario;

        if (valorOperacao == 0)
        {
            _logger.LogWarning(
                "Valor operação zero para cliente {ClienteId}, ticker {Ticker}. Pulando cálculo de IR.",
                clienteId, ticker);
            return;
        }

        var cliente = await _clienteQueryRepository.GetByIdAsync(clienteId, cancellationToken);
        if (cliente == null)
        {
            _logger.LogError(
                "Cliente {ClienteId} não encontrado para cálculo de IR.",
                clienteId);
            return;
        }

        if (string.IsNullOrWhiteSpace(cliente.Cpf))
        {
            _logger.LogError(
                "Cliente {ClienteId} sem CPF cadastrado. Pulando cálculo de IR.",
                clienteId);
            return;
        }

        var calculoIr = _calculadoraIrService.Calcular(valorOperacao);

        _logger.LogInformation(
            "Valor operação: {ValorOperacao:C}, Alíquota: {Aliquota}, Valor IR: {ValorIR:C}",
            valorOperacao, calculoIr.Aliquota, calculoIr.ValorIR);

        var dto = new IrDedoDuroDto
        {
            ClienteId = clienteId,
            Cpf = cliente.Cpf,
            Ticker = ticker,
            TipoOperacao = "COMPRA",
            Quantidade = quantidade,
            PrecoUnitario = precoUnitario,
            ValorOperacao = valorOperacao,
            Aliquota = calculoIr.Aliquota,
            ValorIR = calculoIr.ValorIR,
            DataOperacao = dataOperacao
        };

        // TODO: Publicar evento de IR via EventBus (BuildingBlocks.Infrastructure)
        _logger.LogInformation(
            "IR calculado para cliente {ClienteId}: {ValorIR:C}",
            clienteId, calculoIr.ValorIR);
    }
}
