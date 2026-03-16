using HomeBrokerItau.Modules.Clientes.Domain.Entities;

namespace HomeBrokerItau.Modules.Clientes.Application.Interfaces;

public interface IContaGraficaRepository
{
    Task<ContaGrafica?> ObterPorIdAsync(long id, CancellationToken cancellationToken = default);
    Task<ContaGrafica?> ObterPorClienteIdAsync(long clienteId, CancellationToken cancellationToken = default);
    Task AdicionarAsync(ContaGrafica contaGrafica, CancellationToken cancellationToken = default);
}
