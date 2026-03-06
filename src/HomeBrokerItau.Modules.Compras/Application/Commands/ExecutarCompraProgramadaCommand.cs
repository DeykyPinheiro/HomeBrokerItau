using MediatR;

namespace HomeBrokerItau.Modules.Compras.Application.Commands;

public class ExecutarCompraProgramadaCommand : IRequest<Result<ExecucaoCompraResult>>
{
    public DateTime DataReferencia { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}

public class ExecucaoCompraResult
{
    public int TotalClientes { get; set; }
    public DateTime DataExecucao { get; set; }
    public bool Sucesso { get; set; }
}
