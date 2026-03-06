using FluentAssertions;
using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Custodia.Domain.Entities;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.Services;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.ValueObjects;

namespace HomeBrokerItau.IntegrationTests.Tests.Rebalanceamento;

public class AnalisadorDesvioProporcaoServiceTests
{
    private readonly AnalisadorDesvioProporcaoService _service;

    public AnalisadorDesvioProporcaoServiceTests()
    {
        _service = new AnalisadorDesvioProporcaoService();
    }

    [Theory]
    [InlineData(20, 30, 10)]   // Sobre-alocado em 10%
    [InlineData(20, 15, -5)]   // Sub-alocado em 5%
    [InlineData(20, 20, 0)]    // Alinhado
    [Trait("Category", "RebalanceamentoDesvio")]
    public void AnalisarDesvios_DeveCalcularDiferencaPercentualCorretamente(
        decimal percentualAlvo, decimal percentualReal, decimal diferencaEsperada)
    {
        // Arrange
        var valorTotal = 1000m;
        var valorReal = valorTotal * (percentualReal / 100m);
        var valorAlvo = valorTotal * (percentualAlvo / 100m);
        var preco = 10m;
        var quantidade = valorReal / preco;

        var posicoes = new List<PosicaoAtivo>
        {
            new() { Ticker = "PETR4", Quantidade = quantidade, PrecoMedio = 8m }
        };

        var cesta = CriarCesta(new[] { ("PETR4", percentualAlvo) });
        var cotacoes = new CotacoesDto
        {
            Precos = new Dictionary<string, decimal> { ["PETR4"] = preco }
        };

        // Act
        var desvios = _service.AnalisarDesvios(posicoes, cesta, cotacoes).ToList();

        // Assert
        desvios.Should().ContainSingle();
        desvios.First().DiferencaPercentual.Should().BeApproximately(diferencaEsperada, 0.1m);
    }

    [Fact]
    [Trait("Category", "RebalanceamentoDesvio")]
    public void AnalisarDesvios_ComCotacaoZero_DeveIgnorarAtivo()
    {
        // Arrange
        var posicoes = new List<PosicaoAtivo>
        {
            new() { Ticker = "PETR4", Quantidade = 10, PrecoMedio = 8m }
        };

        var cesta = CriarCesta(new[] { ("PETR4", 20m) });
        var cotacoes = new CotacoesDto
        {
            Precos = new Dictionary<string, decimal> { ["PETR4"] = 0m }
        };

        // Act
        var desvios = _service.AnalisarDesvios(posicoes, cesta, cotacoes).ToList();

        // Assert - valor real será 0, então percentual real será 0%
        desvios.Should().ContainSingle();
        desvios.First().PercentualReal.Should().Be(0);
    }

    [Fact]
    [Trait("Category", "RebalanceamentoDesvio")]
    public void IdentificarSobreAlocados_DeveCalcularQuantidadeCorretaParaVenda()
    {
        // Arrange
        // Carteira: PETR4 = R$ 1000 (50%), Alvo = 20%
        // Excedente = 30% de R$ 2000 = R$ 600
        // Preço = R$ 50 => Quantidade a vender = TRUNCAR(600/50) = 12
        var desvios = new List<DesvioProporcao>
        {
            new()
            {
                Ticker = "PETR4",
                PercentualAlvo = 20m,
                PercentualReal = 50m,
                ValorAlvo = 400m,
                ValorReal = 1000m
            }
        };

        var custodia = new List<CustodiaFilhote>
        {
            new(1, "PETR4", 20, 40m) // 20 ações a preço médio 40
        };

        // Act
        var sobreAlocados = _service.IdentificarSobreAlocados(desvios, custodia).ToList();

        // Assert
        sobreAlocados.Should().ContainSingle();
        var petr4 = sobreAlocados.First();
        petr4.Ticker.Should().Be("PETR4");
        petr4.Quantidade.Should().Be(12); // TRUNCAR(600/50)
        petr4.ValorVenda.Should().Be(600m);
    }

    [Fact]
    [Trait("Category", "RebalanceamentoDesvio")]
    public void IdentificarSobreAlocados_NaoDeveVenderMaisQuePosicao()
    {
        // Arrange
        var desvios = new List<DesvioProporcao>
        {
            new()
            {
                Ticker = "PETR4",
                PercentualAlvo = 20m,
                PercentualReal = 90m,
                ValorAlvo = 200m,
                ValorReal = 900m
            }
        };

        var custodia = new List<CustodiaFilhote>
        {
            new(1, "PETR4", 5, 40m) // Apenas 5 ações
        };

        // Act
        var sobreAlocados = _service.IdentificarSobreAlocados(desvios, custodia).ToList();

        // Assert
        sobreAlocados.Should().ContainSingle();
        sobreAlocados.First().Quantidade.Should().Be(5); // Não pode vender mais que tem
    }

    [Fact]
    [Trait("Category", "RebalanceamentoDesvio")]
    public void IdentificarSubAlocados_DeveTruncarQuantidade()
    {
        // Arrange
        var desvios = new List<DesvioProporcao>
        {
            new()
            {
                Ticker = "WEGE3",
                PercentualAlvo = 20m,
                PercentualReal = 10m,
                ValorAlvo = 600m,
                ValorReal = 300m
            }
        };

        var valorDisponivel = 250m;
        var cotacoes = new CotacoesDto
        {
            Precos = new Dictionary<string, decimal> { ["WEGE3"] = 42m }
        };

        // Act
        var subAlocados = _service.IdentificarSubAlocados(desvios, valorDisponivel, cotacoes).ToList();

        // Assert
        subAlocados.Should().ContainSingle();
        var wege3 = subAlocados.First();
        // 250 / 42 = 5.95 => TRUNCAR = 5
        wege3.QuantidadeAComprar.Should().Be(5);
        wege3.ValorEfetivoCompra.Should().Be(210m); // 5 * 42
    }

    [Fact]
    [Trait("Category", "RebalanceamentoDesvio")]
    public void DesvioProporcao_NecessitaRebalanceamento_DeveRespeitarLimiar()
    {
        // Arrange
        var desvio4Porcento = new DesvioProporcao
        {
            Ticker = "TEST4",
            PercentualAlvo = 20m,
            PercentualReal = 24m // +4%
        };

        var desvio5Porcento = new DesvioProporcao
        {
            Ticker = "TEST4",
            PercentualAlvo = 20m,
            PercentualReal = 25m // +5%
        };

        var desvio6Porcento = new DesvioProporcao
        {
            Ticker = "TEST4",
            PercentualAlvo = 20m,
            PercentualReal = 26m // +6%
        };

        // Act & Assert
        desvio4Porcento.NecessitaRebalanceamento(5m).Should().BeFalse(); // 4% < 5%
        desvio5Porcento.NecessitaRebalanceamento(5m).Should().BeTrue();  // 5% >= 5%
        desvio6Porcento.NecessitaRebalanceamento(5m).Should().BeTrue();  // 6% >= 5%
    }

    [Fact]
    [Trait("Category", "RebalanceamentoDesvio")]
    public void DesvioProporcao_PropriedadesCalculadas_DevemFuncionarCorretamente()
    {
        // Arrange
        var sobreAlocado = new DesvioProporcao
        {
            Ticker = "PETR4",
            PercentualAlvo = 20m,
            PercentualReal = 30m,
            ValorAlvo = 200m,
            ValorReal = 300m
        };

        var subAlocado = new DesvioProporcao
        {
            Ticker = "WEGE3",
            PercentualAlvo = 20m,
            PercentualReal = 10m,
            ValorAlvo = 200m,
            ValorReal = 100m
        };

        // Act & Assert
        sobreAlocado.DiferencaPercentual.Should().Be(10m);
        sobreAlocado.DiferencaValor.Should().Be(100m);
        sobreAlocado.EstaSobreAlocado.Should().BeTrue();
        sobreAlocado.EstaSubAlocado.Should().BeFalse();

        subAlocado.DiferencaPercentual.Should().Be(-10m);
        subAlocado.DiferencaValor.Should().Be(-100m);
        subAlocado.EstaSobreAlocado.Should().BeFalse();
        subAlocado.EstaSubAlocado.Should().BeTrue();
    }

    private static Cesta CriarCesta(IEnumerable<(string Ticker, decimal Percentual)> ativos)
    {
        var inputs = ativos.Select((a, index) => new AtivoCestaInput(a.Ticker, a.Percentual, index + 1)).ToList();
        // Completar com ativos dummy se necessário para ter 5 ativos
        while (inputs.Count < 5)
        {
            inputs.Add(new AtivoCestaInput($"DUMMY{inputs.Count}", 0m, inputs.Count + 1));
        }

        // Ajustar percentuais para somar 100%
        var soma = inputs.Sum(i => i.Percentual);
        if (soma != 100m)
        {
            var diferenca = 100m - soma;
            var ultimo = inputs.Last();
            inputs[inputs.Count - 1] = new AtivoCestaInput(ultimo.Ticker, ultimo.Percentual + diferenca, ultimo.Ordem);
        }

        var cesta = Cesta.Criar("Cesta Teste", "Cesta para testes", inputs).Value!;
        return cesta;
    }
}
