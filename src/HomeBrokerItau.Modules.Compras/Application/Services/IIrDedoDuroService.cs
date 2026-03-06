namespace HomeBrokerItau.Modules.Compras.Application.Services;

public interface IIrDedoDuroService
{
    Task ProcessarIrDistribuicaoAsync(
        long clienteId,
        string ticker,
        int quantidade,
        decimal precoUnitario,
        DateTime dataOperacao,
        CancellationToken cancellationToken);
}
