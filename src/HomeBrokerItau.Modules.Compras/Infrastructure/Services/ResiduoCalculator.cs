using HomeBrokerItau.Modules.Compras.Domain.Repositories;
using HomeBrokerItau.Modules.Compras.Domain.Services;

namespace HomeBrokerItau.Modules.Compras.Infrastructure.Services;

public class ResiduoCalculator : IResiduoCalculator
{
    private readonly ICustodiaMasterRepository _custodiaMasterRepository;

    public ResiduoCalculator(ICustodiaMasterRepository custodiaMasterRepository)
    {
        _custodiaMasterRepository = custodiaMasterRepository;
    }

    public Task<int> ObterSaldoMasterAsync(string ticker, CancellationToken cancellationToken)
    {
        return _custodiaMasterRepository.ObterSaldoAsync(ticker, cancellationToken);
    }

    public Task AtualizarSaldoMasterAsync(string ticker, int quantidadeResiduo, CancellationToken cancellationToken)
    {
        return _custodiaMasterRepository.AtualizarSaldoAsync(ticker, quantidadeResiduo, cancellationToken);
    }
}