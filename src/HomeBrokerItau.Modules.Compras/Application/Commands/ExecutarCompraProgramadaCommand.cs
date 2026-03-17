using MediatR;
using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Compras.Application.Commands;

public class ExecutarCompraProgramadaCommand : IRequest<Result<ExecucaoCompraResult>>
{
    public DateTime DataReferencia { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}

public class ExecucaoCompraResult
{
    public int TotalClientes { get; set; }
    public decimal ValorTotalConsolidado { get; set; }
    public long CestaId { get; set; }
    public DateTime DataExecucao { get; set; }
    public bool Sucesso { get; set; }
    public int TotalAtivosDistribuidos { get; set; }
    public decimal TotalResiduos { get; set; }
    public int TotalOrdensExecutadas { get; set; }
    public decimal ValorTotalExecutado { get; set; }
}