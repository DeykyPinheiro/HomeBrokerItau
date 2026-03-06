using FluentAssertions;
using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Custodia.Domain.Entities;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.Services;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.ValueObjects;

namespace HomeBrokerItau.IntegrationTests.Tests.Rebalanceamento;

public class RebalanceamentoPorDesvioProporcaoTests
{
    private readonly IAnalisadorDesvioProporcaoService _analisadorDesvio;

    public RebalanceamentoPorDesvioProporcaoTests()
    {
        _analisadorDesvio = new AnalisadorDesvioProporcaoService();
    }

    [Fact]
    [Trait("Category", "RebalanceamentoDesvio")]
    public void AnalisarDesvios_ComCarteiraDivergente_DeveIdentificarDesviosCorretamente()
    {
        // Arrange - Exemplo do enunciado
        var posicoes = new List<PosicaoAtivo>
        {
            new() { Ticker = "PETR4", Quantidade = 24, PrecoMedio = 35m },
            new() { Ticker = "VALE3", Quantidade = 12, PrecoMedio = 60m },
            new() { Ticker = "ITUB4", Quantidade = 18, PrecoMedio = 29m },
            new() { Ticker = "BBDC4", Quantidade = 30, PrecoMedio = 14.5m },
            new() { Ticker = "WEGE3", Quantidade = 6, PrecoMedio = 38m }
        };

        var cesta = CriarCesta(new[] {
            ("PETR4", 20m),
            ("VALE3", 20m),
            ("ITUB4", 20m),
            ("BBDC4", 20m),
            ("WEGE3", 20m)
        });

        var cotacoes = new CotacoesDto
        {
            Precos = new Dictionary<string, decimal>
            {
                ["PETR4"] = 37m,
                ["VALE3"] = 65m,
                ["ITUB4"] = 31m,
                ["BBDC4"] = 15.5m,
                ["WEGE3"] = 42m
            }
        };

        // Act
        var desvios = _analisadorDesvio.AnalisarDesvios(posicoes, cesta, cotacoes).ToList();

        // Assert
        desvios.Should().HaveCount(5);

        // PETR4: 30.2% - 20% = +10.2% (SOBRE_ALOCADO)
        var desvioPetr4 = desvios.First(d => d.Ticker == "PETR4");
        desvioPetr4.PercentualReal.Should().BeApproximately(30.2m, 0.1m);
        desvioPetr4.EstaSobreAlocado.Should().BeTrue();
        desvioPetr4.NecessitaRebalanceamento(5m).Should().BeTrue();

        // VALE3: 26.5% - 20% = +6.5% (SOBRE_ALOCADO)
        var desvioVale3 = desvios.First(d => d.Ticker == "VALE3");
        desvioVale3.PercentualReal.Should().BeApproximately(26.5m, 0.1m);
        desvioVale3.EstaSobreAlocado.Should().BeTrue();
        desvioVale3.NecessitaRebalanceamento(5m).Should().BeTrue();

        // ITUB4: 19.0% - 20% = -1.0% (dentro do limiar)
        var desvioItub4 = desvios.First(d => d.Ticker == "ITUB4");
        desvioItub4.PercentualReal.Should().BeApproximately(19.0m, 0.1m);
        desvioItub4.NecessitaRebalanceamento(5m).Should().BeFalse();

        // WEGE3: 8.6% - 20% = -11.4% (SUB_ALOCADO)
        var desvioWege3 = desvios.First(d => d.Ticker == "WEGE3");
        desvioWege3.PercentualReal.Should().BeApproximately(8.6m, 0.1m);
        desvioWege3.EstaSubAlocado.Should().BeTrue();
        desvioWege3.NecessitaRebalanceamento(5m).Should().BeTrue();
    }

    [Fact]
    [Trait("Category", "RebalanceamentoDesvio")]
    public void AnalisarDesvios_ComCarteiraVazia_DeveRetornarListaVazia()
    {
        // Arrange
        var posicoes = new List<PosicaoAtivo>();
        var cesta = CriarCesta(new[] { ("PETR4", 20m), ("VALE3", 20m), ("ITUB4", 20m), ("BBDC4", 20m), ("WEGE3", 20m) });
        var cotacoes = new CotacoesDto { Precos = new Dictionary<string, decimal>() };

        // Act
        var desvios = _analisadorDesvio.AnalisarDesvios(posicoes, cesta, cotacoes);

        // Assert
        desvios.Should().BeEmpty();
    }

    [Fact]
    [Trait("Category", "RebalanceamentoDesvio")]
    public void NecessitaRebalanceamento_ComDesvioAcimaDoLimiar_DeveRetornarTrue()
    {
        // Arrange
        var desvios = new List<DesvioProporcao>
        {
            new() { Ticker = "PETR4", PercentualAlvo = 20m, PercentualReal = 30m }, // +10%
            new() { Ticker = "VALE3", PercentualAlvo = 20m, PercentualReal = 20m }  // 0%
        };

        // Act & Assert
        _analisadorDesvio.NecessitaRebalanceamento(desvios, 5m).Should().BeTrue();
    }

    [Fact]
    [Trait("Category", "RebalanceamentoDesvio")]
    public void NecessitaRebalanceamento_ComDesvioAbaixoDoLimiar_DeveRetornarFalse()
    {
        // Arrange
        var desvios = new List<DesvioProporcao>
        {
            new() { Ticker = "PETR4", PercentualAlvo = 20m, PercentualReal = 22m }, // +2%
            new() { Ticker = "VALE3", PercentualAlvo = 20m, PercentualReal = 19m }  // -1%
        };

        // Act & Assert
        _analisadorDesvio.NecessitaRebalanceamento(desvios, 5m).Should().BeFalse();
    }

    [Fact]
    [Trait("Category", "RebalanceamentoDesvio")]
    public void IdentificarSobreAlocados_DeveRetornarApenasAtivosSobreAlocados()
    {
        // Arrange
        var desvios = new List<DesvioProporcao>
        {
            new() { Ticker = "PETR4", PercentualAlvo = 20m, PercentualReal = 30m, ValorAlvo = 600m, ValorReal = 900m },
            new() { Ticker = "VALE3", PercentualAlvo = 20m, PercentualReal = 15m, ValorAlvo = 600m, ValorReal = 450m },
            new() { Ticker = "ITUB4", PercentualAlvo = 20m, PercentualReal = 25m, ValorAlvo = 600m, ValorReal = 750m }
        };

        var custodia = new List<CustodiaFilhote>
        {
            new(1, "PETR4", 24, 35m),
            new(1, "VALE3", 10, 60m),
            new(1, "ITUB4", 25, 28m)
        };

        // Act
        var sobreAlocados = _analisadorDesvio.IdentificarSobreAlocados(desvios, custodia).ToList();

        // Assert
        sobreAlocados.Should().HaveCount(2);
        sobreAlocados.Should().Contain(s => s.Ticker == "PETR4");
        sobreAlocados.Should().Contain(s => s.Ticker == "ITUB4");
        sobreAlocados.Should().NotContain(s => s.Ticker == "VALE3");
    }

    [Fact]
    [Trait("Category", "RebalanceamentoDesvio")]
    public void IdentificarSubAlocados_DeveDistribuirValorProporcionalmente()
    {
        // Arrange
        var desvios = new List<DesvioProporcao>
        {
            new() { Ticker = "WEGE3", PercentualAlvo = 20m, PercentualReal = 8m, ValorAlvo = 600m, ValorReal = 240m },
            new() { Ticker = "ABEV3", PercentualAlvo = 20m, PercentualReal = 10m, ValorAlvo = 600m, ValorReal = 300m }
        };

        var valorDisponivel = 500m;
        var cotacoes = new CotacoesDto
        {
            Precos = new Dictionary<string, decimal>
            {
                ["WEGE3"] = 42m,
                ["ABEV3"] = 15m
            }
        };

        // Act
        var subAlocados = _analisadorDesvio.IdentificarSubAlocados(desvios, valorDisponivel, cotacoes).ToList();

        // Assert
        subAlocados.Should().HaveCount(2);

        // Déficits: WEGE3 = 12%, ABEV3 = 10%
        // Total déficit = 22%
        // WEGE3 deve receber: 12/22 * 500 = 272.72
        // ABEV3 deve receber: 10/22 * 500 = 227.27
        var wege3 = subAlocados.First(s => s.Ticker == "WEGE3");
        wege3.ValorAComprar.Should().BeApproximately(272.73m, 0.01m);

        var abev3 = subAlocados.First(s => s.Ticker == "ABEV3");
        abev3.ValorAComprar.Should().BeApproximately(227.27m, 0.01m);
    }

    [Fact]
    [Trait("Category", "RebalanceamentoDesvio")]
    public void IdentificarSubAlocados_ComValorZero_DeveRetornarListaVazia()
    {
        // Arrange
        var desvios = new List<DesvioProporcao>
        {
            new() { Ticker = "WEGE3", PercentualAlvo = 20m, PercentualReal = 8m }
        };

        var cotacoes = new CotacoesDto { Precos = new Dictionary<string, decimal> { ["WEGE3"] = 42m } };

        // Act
        var subAlocados = _analisadorDesvio.IdentificarSubAlocados(desvios, 0m, cotacoes);

        // Assert
        subAlocados.Should().BeEmpty();
    }

    private static Cesta CriarCesta(IEnumerable<(string Ticker, decimal Percentual)> ativos)
    {
        var cesta = Cesta.Criar("Cesta Teste", "Cesta para testes", ativos.Select((a, index) =>
            new AtivoCestaInput(a.Ticker, a.Percentual, index + 1)).ToList()).Value!;
        return cesta;
    }
}
