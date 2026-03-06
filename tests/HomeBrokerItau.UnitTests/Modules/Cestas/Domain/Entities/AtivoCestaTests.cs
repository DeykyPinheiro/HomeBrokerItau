using FluentAssertions;
using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using Xunit;

namespace HomeBrokerItau.UnitTests.Modules.Cestas.Domain.Entities;

public class AtivoCestaTests
{
    [Fact]
    public void Criar_ComDadosValidos_DeveCriarAtivo()
    {
        // Arrange
        var ticker = "PETR4";
        var percentual = 20m;
        var ordem = 1;

        // Act
        var resultado = AtivoCesta.Criar(ticker, percentual, ordem);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        resultado.Value.Should().NotBeNull();
        resultado.Value!.Ticker.Should().Be("PETR4");
        resultado.Value.PercentualAlocacao.Should().Be(percentual);
        resultado.Value.Ordem.Should().Be(ordem);
    }

    [Fact]
    public void Criar_ComTickerVazio_DeveRetornarErro()
    {
        // Arrange
        var ticker = "";
        var percentual = 20m;
        var ordem = 1;

        // Act
        var resultado = AtivoCesta.Criar(ticker, percentual, ordem);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("Ticker"));
    }

    [Fact]
    public void Criar_ComPercentualZero_DeveRetornarErro()
    {
        // Arrange
        var ticker = "PETR4";
        var percentual = 0m;
        var ordem = 1;

        // Act
        var resultado = AtivoCesta.Criar(ticker, percentual, ordem);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("maior que 0") || e.Contains("> 0"));
    }

    [Fact]
    public void Criar_ComPercentualMaiorQue100_DeveRetornarErro()
    {
        // Arrange
        var ticker = "PETR4";
        var percentual = 101m;
        var ordem = 1;

        // Act
        var resultado = AtivoCesta.Criar(ticker, percentual, ordem);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("100"));
    }

    [Fact]
    public void Criar_ComOrdem0_DeveRetornarErro()
    {
        // Arrange
        var ticker = "PETR4";
        var percentual = 20m;
        var ordem = 0;

        // Act
        var resultado = AtivoCesta.Criar(ticker, percentual, ordem);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("Ordem") || e.Contains("ordem"));
    }

    [Fact]
    public void Criar_ComOrdem6_DeveRetornarErro()
    {
        // Arrange
        var ticker = "PETR4";
        var percentual = 20m;
        var ordem = 6;

        // Act
        var resultado = AtivoCesta.Criar(ticker, percentual, ordem);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("Ordem") || e.Contains("ordem"));
    }

    [Fact]
    public void Criar_ComTickerMinusculo_DeveConverterParaMaiusculo()
    {
        // Arrange
        var ticker = "petr4";
        var percentual = 20m;
        var ordem = 1;

        // Act
        var resultado = AtivoCesta.Criar(ticker, percentual, ordem);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        resultado.Value!.Ticker.Should().Be("PETR4");
    }

    [Fact]
    public void Criar_ComTickerComEspacos_DeveRemoverEspacos()
    {
        // Arrange
        var ticker = "  PETR4  ";
        var percentual = 20m;
        var ordem = 1;

        // Act
        var resultado = AtivoCesta.Criar(ticker, percentual, ordem);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        resultado.Value!.Ticker.Should().Be("PETR4");
    }

    [Fact]
    public void Criar_ComTickerMaiorQue10Caracteres_DeveRetornarErro()
    {
        // Arrange
        var ticker = "PETR4F12345"; // 11 caracteres
        var percentual = 20m;
        var ordem = 1;

        // Act
        var resultado = AtivoCesta.Criar(ticker, percentual, ordem);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("10") || e.Contains("caracteres"));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void Criar_ComOrdemValida_DeveCriarAtivo(int ordem)
    {
        // Arrange
        var ticker = "PETR4";
        var percentual = 20m;

        // Act
        var resultado = AtivoCesta.Criar(ticker, percentual, ordem);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        resultado.Value!.Ordem.Should().Be(ordem);
    }
}
