using HomeBrokerItau.Modules.Compras.Application.DTOs;
using HomeBrokerItau.Modules.Compras.Domain.ValueObjects;

namespace HomeBrokerItau.Modules.Compras.Domain.Services;

public class DistribuidorProporcionalService : IDistribuidorProporcionalService
{
    public IReadOnlyCollection<DistribuicaoCalculada> CalcularDistribuicao(
        IReadOnlyCollection<ProporcaoCliente> proporcoes,
        IReadOnlyCollection<QuantidadeAtivoDto> quantidades)
    {
        if (proporcoes == null || proporcoes.Count == 0)
            return Array.Empty<DistribuicaoCalculada>();

        if (quantidades == null || quantidades.Count == 0)
            return Array.Empty<DistribuicaoCalculada>();

        var distribuicoes = new List<DistribuicaoCalculada>();

        foreach (var ativo in quantidades)
        {
            var quantidadeTotalDisponivel = ativo.QuantidadeCalculada + ativo.SaldoMasterDisponivel;

            if (quantidadeTotalDisponivel <= 0)
                continue;

            var quantidadeDistribuidaTotal = 0;

            foreach (var proporcao in proporcoes)
            {
                var quantidadeCliente = (int)Math.Truncate(proporcao.Proporcao * quantidadeTotalDisponivel);

                if (quantidadeCliente > 0)
                {
                    distribuicoes.Add(new DistribuicaoCalculada
                    {
                        ClienteId = proporcao.ClienteId,
                        Ticker = ativo.Ticker,
                        QuantidadeDistribuida = quantidadeCliente,
                        ProporcaoAplicada = proporcao.Proporcao,
                        QuantidadeTotalDisponivel = quantidadeTotalDisponivel,
                        Residuo = 0
                    });

                    quantidadeDistribuidaTotal += quantidadeCliente;
                }
            }

            var residuo = quantidadeTotalDisponivel - quantidadeDistribuidaTotal;

            foreach (var dist in distribuicoes.Where(d => d.Ticker == ativo.Ticker))
            {
                var index = distribuicoes.IndexOf(dist);
                distribuicoes[index] = dist with { Residuo = residuo };
            }
        }

        return distribuicoes.AsReadOnly();
    }
}
