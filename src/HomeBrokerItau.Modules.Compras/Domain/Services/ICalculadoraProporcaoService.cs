using HomeBrokerItau.Modules.Compras.Application.DTOs;
using HomeBrokerItau.Modules.Compras.Domain.ValueObjects;

namespace HomeBrokerItau.Modules.Compras.Domain.Services;

public interface ICalculadoraProporcaoService
{
    IReadOnlyCollection<ProporcaoCliente> CalcularProporcoes(IReadOnlyCollection<ClienteAporteDto> clientes);
}
