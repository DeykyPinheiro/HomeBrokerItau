using HomeBrokerItau.Modules.Compras.Application.DTOs;
using HomeBrokerItau.Modules.Compras.Domain.ValueObjects;

namespace HomeBrokerItau.Modules.Compras.Domain.Services;

public class CalculadoraProporcaoService : ICalculadoraProporcaoService
{
    public IReadOnlyCollection<ProporcaoCliente> CalcularProporcoes(IReadOnlyCollection<ClienteAporteDto> clientes)
    {
        if (clientes == null || clientes.Count == 0)
            return Array.Empty<ProporcaoCliente>();

        var totalAportes = clientes.Sum(c => c.ValorAporte);

        if (totalAportes == 0)
            return Array.Empty<ProporcaoCliente>();

        var proporcoes = clientes
            .Select(c => new ProporcaoCliente
            {
                ClienteId = c.ClienteId,
                Nome = c.Nome,
                ValorAporte = c.ValorAporte,
                Proporcao = c.ValorAporte / totalAportes
            })
            .OrderByDescending(p => p.Proporcao)
            .ToList();

        return proporcoes.AsReadOnly();
    }
}
