using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Compras.Domain.Events;

public class CompraProgramadaExecutadaEvent : DomainEvent
{
    public DateTime DataExecucao { get; }
    public int TotalClientes { get; }
    public decimal ValorTotalAporte { get; }
    public string CorrelationId { get; }

    public CompraProgramadaExecutadaEvent(
        DateTime dataExecucao,
        int totalClientes,
        decimal valorTotalAporte,
        string correlationId)
    {
        DataExecucao = dataExecucao;
        TotalClientes = totalClientes;
        ValorTotalAporte = valorTotalAporte;
        CorrelationId = correlationId;
    }
}
