using HomeBrokerItau.Modules.Compras.Application.DTOs;
using HomeBrokerItau.Modules.Compras.Application.Services;
using HomeBrokerItau.Modules.Compras.Domain.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace HomeBrokerItau.UnitTests.Modules.Compras.Application.Services;

public class CalculadoraQuantidadeServiceTests
{
    private readonly Mock<ICotacaoProvider> _cotacaoProviderMock;
    private readonly Mock<IResiduoCalculator> _residuoCalculatorMock;
    private readonly Mock<ILogger<CalculadoraQuantidadeService>> _loggerMock;
    private readonly CalculadoraQuantidadeService _service;

    public CalculadoraQuantidadeServiceTests()
    {
        _cotacaoProviderMock = new Mock<ICotacaoProvider>();
        _residuoCalculatorMock = new Mock<IResiduoCalculator>();
        _loggerMock = new Mock<ILogger<CalculadoraQuantidadeService>>();
        _service = new CalculadoraQuantidadeService(
            _cotacaoProviderMock.Object,
            _residuoCalculatorMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task CalcularQuantidadesAsync_ComCotacaoESaldoZero_DeveRetornarQuantidadeCalculada()
    {
        // Arrange - Exemplo do enunciado: PETR4 com R$ 1.050 e cotação R$ 35
        var consolidacao = new ConsolidacaoCompraDto
        {
            CestaId = 1,
            Ativos = new List<AtivoConsolidadoDto>
            {
                new() { Ticker = "PETR4", Percentual = 30m, ValorAlocado = 1050m }
            }.AsReadOnly()
        };

        _cotacaoProviderMock
            .Setup(x => x.ObterCotacoesAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<CotacaoDto>
            {
                new() { Ticker = "PETR4", PrecoFechamento = 35.00m, DataPregao = new DateTime(2026, 1, 5) }
            }.AsReadOnly());

        _residuoCalculatorMock
            .Setup(x => x.ObterSaldoMasterAsync("PETR4", It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        // Act
        var result = await _service.CalcularQuantidadesAsync(consolidacao, CancellationToken.None);

        // Assert - TRUNCAR(1050 / 35) = 30
        Assert.Single(result);
        Assert.Equal("PETR4", result.First().Ticker);
        Assert.Equal(30, result.First().QuantidadeCalculada);
        Assert.Equal(0, result.First().SaldoMasterDisponivel);
        Assert.Equal(30, result.First().QuantidadeFinalComprar);
        Assert.Equal(0, result.First().ResiduoParaMaster);
    }

    [Fact]
    public async Task CalcularQuantidadesAsync_ComSaldoMaster_DeveDescontarSaldo()
    {
        // Arrange - Exemplo do enunciado: PETR4 com saldo master de 2 ações
        var consolidacao = new ConsolidacaoCompraDto
        {
            CestaId = 1,
            Ativos = new List<AtivoConsolidadoDto>
            {
                new() { Ticker = "PETR4", Percentual = 30m, ValorAlocado = 1050m }
            }.AsReadOnly()
        };

        _cotacaoProviderMock
            .Setup(x => x.ObterCotacoesAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<CotacaoDto>
            {
                new() { Ticker = "PETR4", PrecoFechamento = 35.00m, DataPregao = new DateTime(2026, 1, 5) }
            }.AsReadOnly());

        _residuoCalculatorMock
            .Setup(x => x.ObterSaldoMasterAsync("PETR4", It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);

        // Act
        var result = await _service.CalcularQuantidadesAsync(consolidacao, CancellationToken.None);

        // Assert - 30 calculadas - 2 saldo = 28 final
        Assert.Single(result);
        Assert.Equal(30, result.First().QuantidadeCalculada);
        Assert.Equal(2, result.First().SaldoMasterDisponivel);
        Assert.Equal(28, result.First().QuantidadeFinalComprar);
        Assert.Equal(0, result.First().ResiduoParaMaster);
    }

    [Fact]
    public async Task CalcularQuantidadesAsync_SaldoMaiorQueQuantidade_DeveZerarQuantidadeFinal()
    {
        // Arrange
        var consolidacao = new ConsolidacaoCompraDto
        {
            CestaId = 1,
            Ativos = new List<AtivoConsolidadoDto>
            {
                new() { Ticker = "WEGE3", Percentual = 10m, ValorAlocado = 350m }
            }.AsReadOnly()
        };

        _cotacaoProviderMock
            .Setup(x => x.ObterCotacoesAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<CotacaoDto>
            {
                new() { Ticker = "WEGE3", PrecoFechamento = 40.00m, DataPregao = new DateTime(2026, 1, 5) }
            }.AsReadOnly());

        _residuoCalculatorMock
            .Setup(x => x.ObterSaldoMasterAsync("WEGE3", It.IsAny<CancellationToken>()))
            .ReturnsAsync(10); // Saldo maior que quantidade calculada (8)

        // Act
        var result = await _service.CalcularQuantidadesAsync(consolidacao, CancellationToken.None);

        // Assert - TRUNCAR(350 / 40) = 8, saldo 10, final = 0, residuo = 2
        Assert.Single(result);
        Assert.Equal(8, result.First().QuantidadeCalculada);
        Assert.Equal(10, result.First().SaldoMasterDisponivel);
        Assert.Equal(0, result.First().QuantidadeFinalComprar);
        Assert.Equal(2, result.First().ResiduoParaMaster);
    }

    [Fact]
    public async Task CalcularQuantidadesAsync_ValorMenorQueCotacao_DeveRetornarQuantidadeZero()
    {
        // Arrange
        var consolidacao = new ConsolidacaoCompraDto
        {
            CestaId = 1,
            Ativos = new List<AtivoConsolidadoDto>
            {
                new() { Ticker = "PETR4", Percentual = 30m, ValorAlocado = 30m }
            }.AsReadOnly()
        };

        _cotacaoProviderMock
            .Setup(x => x.ObterCotacoesAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<CotacaoDto>
            {
                new() { Ticker = "PETR4", PrecoFechamento = 35.00m, DataPregao = new DateTime(2026, 1, 5) }
            }.AsReadOnly());

        _residuoCalculatorMock
            .Setup(x => x.ObterSaldoMasterAsync("PETR4", It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        // Act
        var result = await _service.CalcularQuantidadesAsync(consolidacao, CancellationToken.None);

        // Assert - TRUNCAR(30 / 35) = 0
        Assert.Single(result);
        Assert.Equal(0, result.First().QuantidadeCalculada);
        Assert.Equal(0, result.First().QuantidadeFinalComprar);
    }

    [Fact]
    public async Task CalcularQuantidadesAsync_CotacaoNaoEncontrada_DeveLancarExcecao()
    {
        // Arrange
        var consolidacao = new ConsolidacaoCompraDto
        {
            CestaId = 1,
            Ativos = new List<AtivoConsolidadoDto>
            {
                new() { Ticker = "PETR4", Percentual = 30m, ValorAlocado = 1050m }
            }.AsReadOnly()
        };

        _cotacaoProviderMock
            .Setup(x => x.ObterCotacoesAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<CotacaoDto>().AsReadOnly());

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CalcularQuantidadesAsync(consolidacao, CancellationToken.None));

        Assert.Contains("PETR4", ex.Message);
    }

    [Fact]
    public async Task CalcularQuantidadesAsync_MultiplosAtivos_DeveCalcularTodos()
    {
        // Arrange - Exemplo completo do enunciado
        var consolidacao = new ConsolidacaoCompraDto
        {
            CestaId = 1,
            Ativos = new List<AtivoConsolidadoDto>
            {
                new() { Ticker = "PETR4", Percentual = 30m, ValorAlocado = 1050m },
                new() { Ticker = "VALE3", Percentual = 25m, ValorAlocado = 875m },
                new() { Ticker = "ITUB4", Percentual = 20m, ValorAlocado = 700m },
                new() { Ticker = "BBDC4", Percentual = 15m, ValorAlocado = 525m },
                new() { Ticker = "WEGE3", Percentual = 10m, ValorAlocado = 350m }
            }.AsReadOnly()
        };

        _cotacaoProviderMock
            .Setup(x => x.ObterCotacoesAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<CotacaoDto>
            {
                new() { Ticker = "PETR4", PrecoFechamento = 35.00m, DataPregao = new DateTime(2026, 1, 5) },
                new() { Ticker = "VALE3", PrecoFechamento = 62.00m, DataPregao = new DateTime(2026, 1, 5) },
                new() { Ticker = "ITUB4", PrecoFechamento = 30.00m, DataPregao = new DateTime(2026, 1, 5) },
                new() { Ticker = "BBDC4", PrecoFechamento = 15.00m, DataPregao = new DateTime(2026, 1, 5) },
                new() { Ticker = "WEGE3", PrecoFechamento = 40.00m, DataPregao = new DateTime(2026, 1, 5) }
            }.AsReadOnly());

        _residuoCalculatorMock
            .Setup(x => x.ObterSaldoMasterAsync("PETR4", It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);
        _residuoCalculatorMock
            .Setup(x => x.ObterSaldoMasterAsync("VALE3", It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        _residuoCalculatorMock
            .Setup(x => x.ObterSaldoMasterAsync("ITUB4", It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        _residuoCalculatorMock
            .Setup(x => x.ObterSaldoMasterAsync("BBDC4", It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        _residuoCalculatorMock
            .Setup(x => x.ObterSaldoMasterAsync("WEGE3", It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        // Act
        var result = await _service.CalcularQuantidadesAsync(consolidacao, CancellationToken.None);

        // Assert
        Assert.Equal(5, result.Count);

        // PETR4: TRUNCAR(1050 / 35) = 30 - 2 saldo = 28
        var petr4 = result.First(r => r.Ticker == "PETR4");
        Assert.Equal(30, petr4.QuantidadeCalculada);
        Assert.Equal(28, petr4.QuantidadeFinalComprar);

        // VALE3: TRUNCAR(875 / 62) = 14 - 0 saldo = 14
        var vale3 = result.First(r => r.Ticker == "VALE3");
        Assert.Equal(14, vale3.QuantidadeCalculada);
        Assert.Equal(14, vale3.QuantidadeFinalComprar);

        // ITUB4: TRUNCAR(700 / 30) = 23 - 1 saldo = 22
        var itub4 = result.First(r => r.Ticker == "ITUB4");
        Assert.Equal(23, itub4.QuantidadeCalculada);
        Assert.Equal(22, itub4.QuantidadeFinalComprar);

        // BBDC4: TRUNCAR(525 / 15) = 35 - 0 saldo = 35
        var bbdc4 = result.First(r => r.Ticker == "BBDC4");
        Assert.Equal(35, bbdc4.QuantidadeCalculada);
        Assert.Equal(35, bbdc4.QuantidadeFinalComprar);

        // WEGE3: TRUNCAR(350 / 40) = 8 - 0 saldo = 8
        var wege3 = result.First(r => r.Ticker == "WEGE3");
        Assert.Equal(8, wege3.QuantidadeCalculada);
        Assert.Equal(8, wege3.QuantidadeFinalComprar);
    }

    [Fact]
    public async Task CalcularQuantidadesAsync_TruncamentoCorreto_DeveArredondarParaBaixo()
    {
        // Arrange - Teste específico para validar truncamento
        var consolidacao = new ConsolidacaoCompraDto
        {
            CestaId = 1,
            Ativos = new List<AtivoConsolidadoDto>
            {
                new() { Ticker = "TEST3", Percentual = 100m, ValorAlocado = 100m }
            }.AsReadOnly()
        };

        _cotacaoProviderMock
            .Setup(x => x.ObterCotacoesAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<CotacaoDto>
            {
                new() { Ticker = "TEST3", PrecoFechamento = 3m, DataPregao = new DateTime(2026, 1, 5) }
            }.AsReadOnly());

        _residuoCalculatorMock
            .Setup(x => x.ObterSaldoMasterAsync("TEST3", It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        // Act
        var result = await _service.CalcularQuantidadesAsync(consolidacao, CancellationToken.None);

        // Assert - TRUNCAR(100 / 3) = 33 (não 33.33)
        Assert.Equal(33, result.First().QuantidadeCalculada);
    }
}
