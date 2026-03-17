using HomeBrokerItau.Modules.Compras.Domain.Enums;
using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Compras.Domain.Entities;

public class CompraProgramada : Entity
{
    public Guid ClienteId { get; private set; }
    public Guid CestaId { get; private set; }
    public decimal ValorAporte { get; private set; }
    public DateTime DataProgramada { get; private set; }
    public StatusCompra Status { get; private set; }
    public DateTime? DataExecucao { get; private set; }
    public string? CorrelationId { get; private set; }
    public string? Erro { get; private set; }

    private CompraProgramada() { }

    public CompraProgramada(Guid clienteId, Guid cestaId, decimal valorAporte, DateTime dataProgramada)
    {
        ClienteId = clienteId;
        CestaId = cestaId;
        ValorAporte = valorAporte;
        DataProgramada = dataProgramada.Date;
        Status = StatusCompra.Programada;
    }

    public void MarcarComoExecutada(string correlationId)
    {
        Status = StatusCompra.Executada;
        DataExecucao = DateTime.UtcNow;
        CorrelationId = correlationId;
        SetUpdatedAt();
    }

    public void MarcarComoCancelada()
    {
        Status = StatusCompra.Cancelada;
        SetUpdatedAt();
    }

    public void MarcarComoFalha(string erro, string correlationId)
    {
        Status = StatusCompra.Falha;
        Erro = erro;
        DataExecucao = DateTime.UtcNow;
        CorrelationId = correlationId;
        SetUpdatedAt();
    }
}
