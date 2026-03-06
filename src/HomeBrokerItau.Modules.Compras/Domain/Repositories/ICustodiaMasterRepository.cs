namespace HomeBrokerItau.Modules.Compras.Domain.Repositories;

public interface ICustodiaMasterRepository
{
    Task<int> ObterSaldoAsync(string ticker, CancellationToken cancellationToken);
    Task AtualizarSaldoAsync(string ticker, int quantidade, CancellationToken cancellationToken);
}
