namespace HomeBrokerItau.Modules.Compras.Domain.Services;

public interface IResiduoCalculator
{
    Task<int> ObterSaldoMasterAsync(string ticker, CancellationToken cancellationToken);
    Task AtualizarSaldoMasterAsync(string ticker, int quantidadeResiduo, CancellationToken cancellationToken);
}
