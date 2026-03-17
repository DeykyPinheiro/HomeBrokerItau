using MediatR;
using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Rebalanceamento.Application.Commands.RebalancearPorMudancaCesta;

public class RebalancearPorMudancaCestaCommand : IRequest<Result<RebalanceamentoResultadoDto>>
{
    public long CestaAnteriorId { get; init; }
    public long CestaNovaId { get; init; }
    public DateTime DataRebalanceamento { get; init; }
}

public class RebalanceamentoResultadoDto
{
    public long RebalanceamentoId { get; init; }
    public int TotalClientesProcessados { get; init; }
    public int TotalVendasRealizadas { get; init; }
    public int TotalComprasRealizadas { get; init; }
    public decimal ValorTotalVendas { get; init; }
    public decimal ValorTotalCompras { get; init; }
    public decimal ValorTotalIr { get; init; }
    public IReadOnlyCollection<RebalanceamentoClienteDto> Clientes { get; init; } = Array.Empty<RebalanceamentoClienteDto>();
}

public class RebalanceamentoClienteDto
{
    public long ClienteId { get; init; }
    public string NomeCliente { get; init; } = string.Empty;
    public IReadOnlyCollection<VendaClienteDto> Vendas { get; init; } = Array.Empty<VendaClienteDto>();
    public IReadOnlyCollection<CompraClienteDto> Compras { get; init; } = Array.Empty<CompraClienteDto>();
    public decimal ValorIr { get; init; }
}

public class VendaClienteDto
{
    public string Ticker { get; init; } = string.Empty;
    public decimal Quantidade { get; init; }
    public decimal PrecoVenda { get; init; }
    public decimal ValorTotal { get; init; }
    public decimal Lucro { get; init; }
}

public class CompraClienteDto
{
    public string Ticker { get; init; } = string.Empty;
    public decimal Quantidade { get; init; }
    public decimal PrecoCompra { get; init; }
    public decimal ValorTotal { get; init; }
}