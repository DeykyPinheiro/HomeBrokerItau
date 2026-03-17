using FluentAssertions;
using HomeBrokerItau.Modules.BuildingBlocks.Domain.ValueObjects;
using Xunit;

namespace HomeBrokerItau.UnitTests.Modules.Clientes.Domain.ValueObjects;

public class ValorMonetarioTests
{
    [Fact]
    public void Criar_ComValorPositivo_DeveCriarInstancia()
    {
        // Arrange
        var valor = 1000m;

        // Act
        var valorMonetario = new ValorMonetario(valor);

        // Assert
        valorMonetario.Should().NotBeNull();
        valorMonetario.Valor.Should().Be(valor);
    }

    [Fact]
    public void Criar_ComValorZero_DeveCriarInstancia()
    {
        // Arrange
        var valor = 0m;

        // Act
        var valorMonetario = new ValorMonetario(valor);

        // Assert
        valorMonetario.Should().NotBeNull();
        valorMonetario.Valor.Should().Be(valor);
    }

    [Fact]
    public void Criar_ComValorNegativo_DeveLancarExcecao()
    {
        // Arrange
        var valor = -100m;

        // Act
        Action act = () => new ValorMonetario(valor);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*negativo*");
    }

    [Fact]
    public void Somar_DoisValores_DeveRetornarSomaCorreta()
    {
        // Arrange
        var valor1 = new ValorMonetario(100m);
        var valor2 = new ValorMonetario(50m);

        // Act
        var resultado = valor1.Somar(valor2);

        // Assert
        resultado.Valor.Should().Be(150m);
    }

    [Fact]
    public void Subtrair_ValorMaiorDoMenor_DeveRetornarDiferencaCorreta()
    {
        // Arrange
        var valor1 = new ValorMonetario(100m);
        var valor2 = new ValorMonetario(30m);

        // Act
        var resultado = valor1.Subtrair(valor2);

        // Assert
        resultado.Valor.Should().Be(70m);
    }

    [Fact]
    public void Subtrair_ValorMenorDoMaior_DeveLancarExcecao()
    {
        // Arrange
        var valor1 = new ValorMonetario(50m);
        var valor2 = new ValorMonetario(100m);

        // Act
        Action act = () => valor1.Subtrair(valor2);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*negativo*");
    }

    [Fact]
    public void Zero_DeveRetornarValorZero()
    {
        // Act
        var resultado = ValorMonetario.Zero;

        // Assert
        resultado.Valor.Should().Be(0m);
    }

    [Fact]
    public void ToString_DeveRetornarValorFormatadoComoMoeda()
    {
        // Arrange
        var valorMonetario = new ValorMonetario(1234.56m);

        // Act
        var resultado = valorMonetario.ToString();

        // Assert
        resultado.Should().Contain("R$");
        resultado.Should().Contain("1.234,56");
    }

    [Fact]
    public void Equals_ComValoresIguais_DeveRetornarTrue()
    {
        // Arrange
        var valor1 = new ValorMonetario(100m);
        var valor2 = new ValorMonetario(100m);

        // Act & Assert
        valor1.Should().Be(valor2);
        valor1.GetHashCode().Should().Be(valor2.GetHashCode());
    }

    [Fact]
    public void Equals_ComValoresDiferentes_DeveRetornarFalse()
    {
        // Arrange
        var valor1 = new ValorMonetario(100m);
        var valor2 = new ValorMonetario(200m);

        // Act & Assert
        valor1.Should().NotBe(valor2);
    }

    [Fact]
    public void Somar_MultiplasVezes_DeveAcumularCorretamente()
    {
        // Arrange
        var valor = new ValorMonetario(100m);

        // Act
        var resultado = valor
            .Somar(new ValorMonetario(50m))
            .Somar(new ValorMonetario(25m))
            .Somar(new ValorMonetario(10m));

        // Assert
        resultado.Valor.Should().Be(185m);
    }

    [Fact]
    public void Criar_ComValorDecimal_DevePreservarPrecisao()
    {
        // Arrange
        var valor = 1234.5678m;

        // Act
        var valorMonetario = new ValorMonetario(valor);

        // Assert
        valorMonetario.Valor.Should().Be(valor);
    }
}
