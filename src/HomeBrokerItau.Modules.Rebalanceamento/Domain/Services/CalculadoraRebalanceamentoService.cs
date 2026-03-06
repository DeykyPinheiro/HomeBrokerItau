using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.ValueObjects;

namespace HomeBrokerItau.Modules.Rebalanceamento.Domain.Services;

public class CalculadoraRebalanceamentoService : ICalculadoraRebalanceamentoService
{
    public AnaliseMudancaCesta AnalisarMudanca(Cesta cestaAnterior, Cesta cestaNova)
    {
        var analise = new AnaliseMudancaCesta();

        var tickersAnterior = cestaAnterior.Ativos.Select(a => a.Ticker.ToUpper()).ToHashSet();
        var tickersNovo = cestaNova.Ativos.Select(a => a.Ticker.ToUpper()).ToHashSet();

        // RN-046: Identificar ativos que saíram
        analise.AtivosSairam = tickersAnterior.Except(tickersNovo).ToList();

        // RN-048: Identificar ativos que entraram
        analise.AtivosEntraram = tickersNovo.Except(tickersAnterior).ToList();

        // RN-049: Identificar ativos que mudaram de percentual
        foreach (var ativoAnterior in cestaAnterior.Ativos)
        {
            var ativoNovo = cestaNova.Ativos.FirstOrDefault(a => a.Ticker.ToUpper() == ativoAnterior.Ticker.ToUpper());

            if (ativoNovo != null)
            {
                if (ativoNovo.PercentualAlocacao != ativoAnterior.PercentualAlocacao)
                {
                    analise.AtivosMudaramPercentual.Add(new MudancaPercentual
                    {
                        Ticker = ativoAnterior.Ticker,
                        PercentualAnterior = ativoAnterior.PercentualAlocacao,
                        PercentualNovo = ativoNovo.PercentualAlocacao
                    });
                }
                else
                {
                    analise.AtivosMantiveram.Add(ativoAnterior.Ticker);
                }
            }
        }

        return analise;
    }

    public IEnumerable<VendaRebalanceamento> CalcularVendas(IEnumerable<PosicaoAtivo> carteira, AnaliseMudancaCesta analise, CotacoesDto cotacoes)
    {
        var vendas = new List<VendaRebalanceamento>();
        var posicoes = carteira.ToList();

        // RN-047: Vender 100% da posição dos ativos que saíram
        foreach (var ticker in analise.AtivosSairam)
        {
            var posicao = posicoes.FirstOrDefault(p => p.Ticker.ToUpper() == ticker.ToUpper());
            if (posicao != null && posicao.Quantidade > 0)
            {
                var precoVenda = cotacoes.Precos.GetValueOrDefault(ticker.ToUpper(), 0);
                if (precoVenda <= 0)
                    throw new InvalidOperationException($"Cotação não disponível para {ticker}");

                vendas.Add(new VendaRebalanceamento
                {
                    Ticker = ticker,
                    Quantidade = posicao.Quantidade,
                    PrecoVenda = precoVenda,
                    PrecoMedio = posicao.PrecoMedio
                });
            }
        }

        // RN-049: Rebalancear ativos que diminuíram de percentual (vender diferença)
        foreach (var mudanca in analise.AtivosMudaramPercentual.Where(m => m.Diferenca < 0))
        {
            var posicao = posicoes.FirstOrDefault(p => p.Ticker.ToUpper() == mudanca.Ticker.ToUpper());
            if (posicao != null && posicao.Quantidade > 0)
            {
                var precoVenda = cotacoes.Precos.GetValueOrDefault(mudanca.Ticker.ToUpper(), 0);
                if (precoVenda <= 0)
                    throw new InvalidOperationException($"Cotação não disponível para {mudanca.Ticker}");

                // Calcular valor total atual da posição
                var valorAtual = posicao.Quantidade * precoVenda;

                // Calcular valor alvo com novo percentual
                var valorTotalCarteira = posicoes.Sum(p => p.Quantidade * cotacoes.Precos.GetValueOrDefault(p.Ticker.ToUpper(), 0));
                var percentualReducao = Math.Abs(mudanca.Diferenca) / 100m;
                var valorAlvo = valorTotalCarteira * percentualReducao;

                // Calcular quantidade a vender
                var quantidadeVender = Math.Truncate(valorAlvo / precoVenda);
                quantidadeVender = Math.Min(quantidadeVender, posicao.Quantidade);

                if (quantidadeVender > 0)
                {
                    vendas.Add(new VendaRebalanceamento
                    {
                        Ticker = mudanca.Ticker,
                        Quantidade = quantidadeVender,
                        PrecoVenda = precoVenda,
                        PrecoMedio = posicao.PrecoMedio
                    });
                }
            }
        }

        return vendas;
    }

    public IEnumerable<CompraRebalanceamento> CalcularCompras(decimal valorDisponivel, AnaliseMudancaCesta analise, CotacoesDto cotacoes)
    {
        var compras = new List<CompraRebalanceamento>();

        if (valorDisponivel <= 0)
            return compras;

        // Calcular percentuais dos ativos que entraram e que aumentaram
        var percentuaisAlvo = new Dictionary<string, decimal>();

        foreach (var ticker in analise.AtivosEntraram)
        {
            // Buscar percentual do ativo na nova cesta
            percentuaisAlvo[ticker] = 0; // Será preenchido externamente
        }

        foreach (var mudanca in analise.AtivosMudaramPercentual.Where(m => m.Diferenca > 0))
        {
            percentuaisAlvo[mudanca.Ticker] = mudanca.Diferenca;
        }

        if (percentuaisAlvo.Count == 0)
            return compras;

        // Normalizar percentuais para 100%
        var somaPercentuais = percentuaisAlvo.Values.Sum();
        if (somaPercentuais == 0)
            return compras;

        // RN-048: Comprar novos ativos proporcionalmente
        foreach (var item in percentuaisAlvo)
        {
            var ticker = item.Key;
            var percentual = item.Value / somaPercentuais;
            var valorParaAtivo = valorDisponivel * percentual;

            var precoCompra = cotacoes.Precos.GetValueOrDefault(ticker.ToUpper(), 0);
            if (precoCompra <= 0)
                throw new InvalidOperationException($"Cotação não disponível para {ticker}");

            // TRUNCAR quantidade (RN-028)
            var quantidade = Math.Truncate(valorParaAtivo / precoCompra);

            if (quantidade > 0)
            {
                compras.Add(new CompraRebalanceamento
                {
                    Ticker = ticker,
                    Quantidade = quantidade,
                    PrecoCompra = precoCompra
                });
            }
        }

        return compras;
    }
}
