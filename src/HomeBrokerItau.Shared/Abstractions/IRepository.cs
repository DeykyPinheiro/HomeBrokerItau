using HomeBrokerItau.Shared.Domain;

namespace HomeBrokerItau.Shared.Abstractions;

public interface IRepository<T> where T : Entity
{
    Task<T?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<T>> ObterTodosAsync(CancellationToken cancellationToken = default);
    Task AdicionarAsync(T entidade, CancellationToken cancellationToken = default);
    Task AtualizarAsync(T entidade, CancellationToken cancellationToken = default);
    Task RemoverAsync(T entidade, CancellationToken cancellationToken = default);
}
