using HomeBrokerItau.Modules.Rebalanceamento.Domain.Entities;

namespace HomeBrokerItau.Modules.Rebalanceamento.Infrastructure.Repositories;

public interface IRebalanceamentoDesvioRepository
{
    Task<RebalanceamentoPorDesvio?> ObterPorIdAsync(long id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<RebalanceamentoPorDesvio>> ObterPorClienteIdAsync(long clienteId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<RebalanceamentoPorDesvio>> ObterPorDataAsync(DateTime data, CancellationToken cancellationToken = default);
    Task AdicionarAsync(RebalanceamentoPorDesvio entidade, CancellationToken cancellationToken = default);
    Task AtualizarAsync(RebalanceamentoPorDesvio entidade, CancellationToken cancellationToken = default);
}

public class RebalanceamentoDesvioRepository : IRebalanceamentoDesvioRepository
{
    private readonly List<RebalanceamentoPorDesvio> _rebalanceamentos = new();

    public Task<RebalanceamentoPorDesvio?> ObterPorIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var rebalanceamento = _rebalanceamentos.FirstOrDefault(r => r.Id == id);
        return Task.FromResult(rebalanceamento);
    }

    public Task<IReadOnlyCollection<RebalanceamentoPorDesvio>> ObterPorClienteIdAsync(long clienteId, CancellationToken cancellationToken = default)
    {
        var result = _rebalanceamentos
            .Where(r => r.ClienteId == clienteId)
            .OrderByDescending(r => r.DataAnalise)
            .ToList();
        return Task.FromResult<IReadOnlyCollection<RebalanceamentoPorDesvio>>(result.AsReadOnly());
    }

    public Task<IReadOnlyCollection<RebalanceamentoPorDesvio>> ObterPorDataAsync(DateTime data, CancellationToken cancellationToken = default)
    {
        var result = _rebalanceamentos
            .Where(r => r.DataAnalise.Date == data.Date)
            .ToList();
        return Task.FromResult<IReadOnlyCollection<RebalanceamentoPorDesvio>>(result.AsReadOnly());
    }

    public Task AdicionarAsync(RebalanceamentoPorDesvio entidade, CancellationToken cancellationToken = default)
    {
        _rebalanceamentos.Add(entidade);
        return Task.CompletedTask;
    }

    public Task AtualizarAsync(RebalanceamentoPorDesvio entidade, CancellationToken cancellationToken = default)
    {
        var index = _rebalanceamentos.FindIndex(r => r.Id == entidade.Id);
        if (index >= 0)
        {
            _rebalanceamentos[index] = entidade;
        }
        return Task.CompletedTask;
    }
}
