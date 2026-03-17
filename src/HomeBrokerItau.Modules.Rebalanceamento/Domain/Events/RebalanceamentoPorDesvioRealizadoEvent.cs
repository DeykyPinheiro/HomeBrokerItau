using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Rebalanceamento.Domain.Events;

public class RebalanceamentoPorDesvioRealizadoEvent : DomainEvent
{
    public long RebalanceamentoId { get; }
    public long ClienteId { get; }
    public DateTime DataAnalise { get; }
    public int TotalDesviosIdentificados { get; }
    public int TotalDesviosSignificativos { get; }
    public int TotalVendasRealizadas { get; }
    public int TotalComprasRealizadas { get; }
    public decimal ValorTotalVendas { get; }
    public decimal ValorTotalCompras { get; }
    public decimal ValorIr { get; }

    public RebalanceamentoPorDesvioRealizadoEvent(
        long rebalanceamentoId,
        long clienteId,
        DateTime dataAnalise,
        int totalDesviosIdentificados,
        int totalDesviosSignificativos,
        int totalVendasRealizadas,
        int totalComprasRealizadas,
        decimal valorTotalVendas,
        decimal valorTotalCompras,
        decimal valorIr)
    {
        RebalanceamentoId = rebalanceamentoId;
        ClienteId = clienteId;
        DataAnalise = dataAnalise;
        TotalDesviosIdentificados = totalDesviosIdentificados;
        TotalDesviosSignificativos = totalDesviosSignificativos;
        TotalVendasRealizadas = totalVendasRealizadas;
        TotalComprasRealizadas = totalComprasRealizadas;
        ValorTotalVendas = valorTotalVendas;
        ValorTotalCompras = valorTotalCompras;
        ValorIr = valorIr;
    }
}
