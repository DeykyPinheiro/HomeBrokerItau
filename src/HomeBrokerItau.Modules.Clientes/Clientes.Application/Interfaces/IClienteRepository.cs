using HomeBrokerItau.Modules.Clientes.Domain.Entities;

namespace HomeBrokerItau.Modules.Clientes.Application.Interfaces;

public interface IClienteRepository
{
    Task<Cliente?> ObterPorIdAsync(long id, CancellationToken cancellationToken = default);
    Task<Cliente?> ObterPorCpfAsync(string cpf, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Cliente>> ListarAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Cliente>> ListarPorStatusAsync(string status, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<bool> ExisteCpfAsync(string cpf, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Cliente cliente, CancellationToken cancellationToken = default);
    Task AtualizarAsync(Cliente cliente, CancellationToken cancellationToken = default);
    Task<int> ContarAsync(CancellationToken cancellationToken = default);
}
