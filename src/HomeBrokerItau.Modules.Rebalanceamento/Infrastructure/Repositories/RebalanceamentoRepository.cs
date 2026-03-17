using HomeBrokerItau.Modules.Rebalanceamento.Domain.Entities;
using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Rebalanceamento.Infrastructure.Repositories;

public interface IRebalanceamentoRepository
{
    Task<RebalanceamentoCesta?> ObterPorIdAsync(long id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<RebalanceamentoCesta>> ObterTodosAsync(CancellationToken cancellationToken = default);
    Task AdicionarAsync(RebalanceamentoCesta entidade, CancellationToken cancellationToken = default);
    Task AtualizarAsync(RebalanceamentoCesta entidade, CancellationToken cancellationToken = default);
}

public class RebalanceamentoRepository : IRebalanceamentoRepository
{
    private readonly List<RebalanceamentoCesta> _rebalanceamentos = new();

    public Task<RebalanceamentoCesta?> ObterPorIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var rebalanceamento = _rebalanceamentos.FirstOrDefault(r => r.Id == id);
        return Task.FromResult(rebalanceamento);
    }

    public Task<IReadOnlyCollection<RebalanceamentoCesta>> ObterTodosAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IReadOnlyCollection<RebalanceamentoCesta>>(_rebalanceamentos.AsReadOnly());
    }

    public Task AdicionarAsync(RebalanceamentoCesta entidade, CancellationToken cancellationToken = default)
    {
        _rebalanceamentos.Add(entidade);
        return Task.CompletedTask;
    }

    public Task AtualizarAsync(RebalanceamentoCesta entidade, CancellationToken cancellationToken = default)
    {
        var index = _rebalanceamentos.FindIndex(r => r.Id == entidade.Id);
        if (index >= 0)
        {
            _rebalanceamentos[index] = entidade;
        }
        return Task.CompletedTask;
    }
}