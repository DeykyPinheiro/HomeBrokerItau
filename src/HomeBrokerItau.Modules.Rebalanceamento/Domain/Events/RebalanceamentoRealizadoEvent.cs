using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Rebalanceamento.Domain.Events;

public class RebalanceamentoRealizadoEvent : DomainEvent
{
    public long RebalanceamentoId { get; }
    public long CestaAnteriorId { get; }
    public long CestaNovaId { get; }
    public int TotalClientesProcessados { get; }
    public int TotalVendasRealizadas { get; }
    public int TotalComprasRealizadas { get; }
    public decimal ValorTotalIr { get; }

    public RebalanceamentoRealizadoEvent(
        long rebalanceamentoId,
        long cestaAnteriorId,
        long cestaNovaId,
        int totalClientesProcessados,
        int totalVendasRealizadas,
        int totalComprasRealizadas,
        decimal valorTotalIr)
    {
        RebalanceamentoId = rebalanceamentoId;
        CestaAnteriorId = cestaAnteriorId;
        CestaNovaId = cestaNovaId;
        TotalClientesProcessados = totalClientesProcessados;
        TotalVendasRealizadas = totalVendasRealizadas;
        TotalComprasRealizadas = totalComprasRealizadas;
        ValorTotalIr = valorTotalIr;
    }
}
