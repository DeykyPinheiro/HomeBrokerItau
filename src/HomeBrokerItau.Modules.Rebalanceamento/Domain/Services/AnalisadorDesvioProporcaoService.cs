using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Custodia.Domain.Entities;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.ValueObjects;

namespace HomeBrokerItau.Modules.Rebalanceamento.Domain.Services;

public class AnalisadorDesvioProporcaoService : IAnalisadorDesvioProporcaoService
{
    public IEnumerable<DesvioProporcao> AnalisarDesvios(IEnumerable<PosicaoAtivo> carteira, Cesta cesta, CotacoesDto cotacoes)
    {
        var desvios = new List<DesvioProporcao>();
        var posicoes = carteira.ToList();

        if (!posicoes.Any())
            return desvios;

        // Calcular valor total da carteira
        var valorTotalCarteira = posicoes.Sum(p =>
        {
            var preco = cotacoes.Precos.GetValueOrDefault(p.Ticker.ToUpper(), 0);
            return p.Quantidade * preco;
        });

        if (valorTotalCarteira <= 0)
            return desvios;

        // Para cada ativo da cesta, calcular o desvio
        foreach (var ativoCesta in cesta.Ativos)
        {
            var ticker = ativoCesta.Ticker.ToUpper();
            var percentualAlvo = ativoCesta.PercentualAlocacao;

            // Buscar posição na carteira do cliente
            var posicao = posicoes.FirstOrDefault(p => p.Ticker.ToUpper() == ticker);
            var precoAtual = cotacoes.Precos.GetValueOrDefault(ticker, 0);

            var quantidadeReal = posicao?.Quantidade ?? 0;
            var valorReal = quantidadeReal * precoAtual;
            var percentualReal = (valorReal / valorTotalCarteira) * 100;

            var valorAlvo = valorTotalCarteira * (percentualAlvo / 100);

            desvios.Add(new DesvioProporcao
            {
                Ticker = ativoCesta.Ticker,
                PercentualAlvo = percentualAlvo,
                PercentualReal = percentualReal,
                ValorAlvo = valorAlvo,
                ValorReal = valorReal
            });
        }

        return desvios;
    }

    public bool NecessitaRebalanceamento(IEnumerable<DesvioProporcao> desvios, decimal limiarPercentual)
    {
        return desvios.Any(d => d.NecessitaRebalanceamento(limiarPercentual));
    }

    public IEnumerable<AtivoSobreAlocado> IdentificarSobreAlocados(IEnumerable<DesvioProporcao> desvios, IEnumerable<CustodiaFilhote> custodia)
    {
        var sobreAlocados = new List<AtivoSobreAlocado>();
        var custodiaList = custodia.ToList();

        foreach (var desvio in desvios.Where(d => d.EstaSobreAlocado))
        {
            var itemCustodia = custodiaList.FirstOrDefault(c =>
                c.Ticker.ToUpper() == desvio.Ticker.ToUpper() && c.Quantidade > 0);

            if (itemCustodia == null)
                continue;

            // Calcular quantidade a vender para realinhar com o percentual alvo
            // Valor excedente = ValorReal - ValorAlvo
            // Quantidade a vender = TRUNCAR(ValorExcedente / PrecoAtual)
            var valorExcedente = desvio.DiferencaValor;
            var precoAtual = desvio.ValorReal / itemCustodia.Quantidade;

            if (precoAtual <= 0)
                continue;

            var quantidadeVender = Math.Truncate(valorExcedente / precoAtual);
            quantidadeVender = Math.Min(quantidadeVender, itemCustodia.Quantidade);

            if (quantidadeVender > 0)
            {
                sobreAlocados.Add(new AtivoSobreAlocado
                {
                    Ticker = desvio.Ticker,
                    Quantidade = quantidadeVender,
                    PrecoAtual = precoAtual,
                    PercentualExcedente = desvio.DiferencaPercentual,
                    PrecoMedio = itemCustodia.PrecoMedio
                });
            }
        }

        return sobreAlocados;
    }

    public IEnumerable<AtivoSubAlocado> IdentificarSubAlocados(IEnumerable<DesvioProporcao> desvios, decimal valorDisponivel, CotacoesDto cotacoes)
    {
        var subAlocados = new List<AtivoSubAlocado>();

        if (valorDisponivel <= 0)
            return subAlocados;

        var desviosSub = desvios.Where(d => d.EstaSubAlocado && d.NecessitaRebalanceamento(5.0m)).ToList();

        if (!desviosSub.Any())
            return subAlocados;

        // Calcular o déficit total percentual
        var deficitTotal = desviosSub.Sum(d => Math.Abs(d.DiferencaPercentual));

        if (deficitTotal <= 0)
            return subAlocados;

        // Distribuir o valor disponível proporcionalmente aos déficits
        foreach (var desvio in desviosSub)
        {
            var precoAtual = cotacoes.Precos.GetValueOrDefault(desvio.Ticker.ToUpper(), 0);

            if (precoAtual <= 0)
                continue;

            var percentualDeficit = Math.Abs(desvio.DiferencaPercentual);
            var proporcao = percentualDeficit / deficitTotal;
            var valorAComprar = valorDisponivel * proporcao;

            subAlocados.Add(new AtivoSubAlocado
            {
                Ticker = desvio.Ticker,
                ValorAComprar = valorAComprar,
                PercentualDeficit = percentualDeficit,
                PrecoAtual = precoAtual
            });
        }

        return subAlocados;
    }
}
