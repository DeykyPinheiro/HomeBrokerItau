using HomeBrokerItau.Modules.Rebalanceamento.Domain.ValueObjects;

namespace HomeBrokerItau.Modules.Rebalanceamento.Application.Services;

public interface ICalculadoraIrVendaService
{
    Task<CalculoIrVenda> CalcularIrAsync(long clienteId, IEnumerable<VendaRebalanceamento> vendas, DateTime mesReferencia, CancellationToken cancellationToken);
}
