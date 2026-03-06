namespace HomeBrokerItau.Modules.Compras.Application.Scheduling;

public interface ICompraScheduler
{
    Task AgendarComprasProgramadasAsync();
    Task AgendarJobImediatoAsync(DateTime dataExecucao);
}
