using HomeBrokerItau.Modules.Cestas.Contracts.Interfaces;
using HomeBrokerItau.Modules.Clientes.Contracts.Interfaces;
using HomeBrokerItau.Modules.Compras.Application.DTOs;
using Microsoft.Extensions.Logging;

namespace HomeBrokerItau.Modules.Compras.Application.Services;

public class CompraConsolidadoraService : ICompraConsolidadoraService
{
    private readonly IClienteQueryRepository _clienteQueryRepository;
    private readonly ICestaQueryRepository _cestaQueryRepository;
    private readonly ILogger<CompraConsolidadoraService> _logger;

    public CompraConsolidadoraService(
        IClienteQueryRepository clienteQueryRepository,
        ICestaQueryRepository cestaQueryRepository,
        ILogger<CompraConsolidadoraService> logger)
    {
        _clienteQueryRepository = clienteQueryRepository;
        _cestaQueryRepository = cestaQueryRepository;
        _logger = logger;
    }

    public async Task<AgrupamentoCompraDto> AgruparClientesAsync(DateTime dataReferencia, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Iniciando agrupamento de clientes para {DataReferencia}", dataReferencia);

        // RN-024: Buscar apenas clientes ativos
        var clientesAtivos = await _clienteQueryRepository.ListarAtivosAsync(cancellationToken);

        if (!clientesAtivos.Any())
        {
            _logger.LogWarning("Nenhum cliente ativo encontrado para agrupamento");
            return new AgrupamentoCompraDto
            {
                DataReferencia = dataReferencia,
                Clientes = Array.Empty<ClienteAporteDto>(),
                ValorTotalConsolidado = 0,
                TotalClientes = 0
            };
        }

        _logger.LogInformation("Total de clientes ativos: {TotalClientes}", clientesAtivos.Count);

        // RN-025: Calcular valor por cliente (ValorMensal / 3)
        var clientesAporte = clientesAtivos.Select(c => new ClienteAporteDto
        {
            ClienteId = c.Id,
            Nome = c.Nome,
            ValorAporte = c.ValorAporteMensal / 3,
            Proporcao = 0
        }).ToList();

        // RN-026: Consolidar valores (somar todos os aportes)
        var valorTotalConsolidado = clientesAporte.Sum(c => c.ValorAporte);

        _logger.LogInformation("Valor total consolidado: {ValorTotal:C}", valorTotalConsolidado);

        return new AgrupamentoCompraDto
        {
            DataReferencia = dataReferencia,
            Clientes = clientesAporte.AsReadOnly(),
            ValorTotalConsolidado = valorTotalConsolidado,
            TotalClientes = clientesAporte.Count
        };
    }

    public async Task<ConsolidacaoCompraDto> ConsolidarCompraAsync(AgrupamentoCompraDto agrupamento, long cestaId, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Iniciando consolidação de compra para cesta {CestaId}", cestaId);

        var cestaDto = await _cestaQueryRepository.GetByIdAsync(cestaId, cancellationToken);
        if (cestaDto == null)
        {
            throw new InvalidOperationException($"Cesta {cestaId} não encontrada");
        }

        _logger.LogInformation("Cesta ativa: {CestaId} com {QuantidadeAtivos} ativos", cestaId, cestaDto.Ativos.Count);

        var ativosConsolidados = cestaDto.Ativos.Select(ativo => new AtivoConsolidadoDto
        {
            Ticker = ativo.CodigoAtivo,
            Percentual = ativo.Percentual,
            ValorAlocado = agrupamento.ValorTotalConsolidado * (ativo.Percentual / 100)
        }).ToList();

        return new ConsolidacaoCompraDto
        {
            CestaId = cestaId,
            Ativos = ativosConsolidados.AsReadOnly()
        };
    }
}
