using HomeBrokerItau.Modules.Compras.Application.DTOs;
using HomeBrokerItau.Modules.Compras.Domain.ValueObjects;

namespace HomeBrokerItau.Modules.Compras.Domain.Services;

public interface IDistribuidorProporcionalService
{
    IReadOnlyCollection<DistribuicaoCalculada> CalcularDistribuicao(
        IReadOnlyCollection<ProporcaoCliente> proporcoes,
        IReadOnlyCollection<QuantidadeAtivoDto> quantidades);
}
