using HomeBrokerItau.Modules.Clientes.Application.Interfaces;
using HomeBrokerItau.Modules.Compras.Application.DTOs;
using HomeBrokerItau.Modules.Compras.Domain.Services;
using HomeBrokerItau.Modules.Compras.Infrastructure.Kafka;
using Microsoft.Extensions.Logging;

namespace HomeBrokerItau.Modules.Compras.Application.Services;

public class IrDedoDuroService : IIrDedoDuroService
{
    private readonly IClienteRepository _clienteRepository;
    private readonly ICalculadoraIrService _calculadoraIrService;
    private readonly IIrDedoDuroProducer _irDedoDuroProducer;
    private readonly ILogger<IrDedoDuroService> _logger;

    public IrDedoDuroService(
        IClienteRepository clienteRepository,
        ICalculadoraIrService calculadoraIrService,
        IIrDedoDuroProducer irDedoDuroProducer,
        ILogger<IrDedoDuroService> logger)
    {
        _clienteRepository = clienteRepository;
        _calculadoraIrService = calculadoraIrService;
        _irDedoDuroProducer = irDedoDuroProducer;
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

        var cliente = await _clienteRepository.ObterPorIdAsync(clienteId, cancellationToken);
        if (cliente == null)
        {
            _logger.LogError(
                "Cliente {ClienteId} não encontrado para cálculo de IR.",
                clienteId);
            return;
        }

        if (string.IsNullOrWhiteSpace(cliente.Cpf?.Valor))
        {
            _logger.LogError(
                "Cliente {ClienteId} sem CPF cadastrado. Pulando publicação de IR.",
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
            Cpf = cliente.Cpf.Valor,
            Ticker = ticker,
            TipoOperacao = "COMPRA",
            Quantidade = quantidade,
            PrecoUnitario = precoUnitario,
            ValorOperacao = valorOperacao,
            Aliquota = calculoIr.Aliquota,
            ValorIR = calculoIr.ValorIR,
            DataOperacao = dataOperacao
        };

        await _irDedoDuroProducer.ProduceAsync(dto, cancellationToken);
    }
}
