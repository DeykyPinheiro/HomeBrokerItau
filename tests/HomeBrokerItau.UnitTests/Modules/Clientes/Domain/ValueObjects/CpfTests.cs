using FluentAssertions;
using HomeBrokerItau.Modules.BuildingBlocks.Domain.ValueObjects;
using Xunit;

namespace HomeBrokerItau.UnitTests.Modules.Clientes.Domain.ValueObjects;

public class CpfTests
{
    [Fact]
    public void Criar_ComCpfValido_DeveCriarInstancia()
    {
        // Arrange
        var cpfValido = "52998224725";

        // Act
        var cpf = new CPF(cpfValido);

        // Assert
        cpf.Should().NotBeNull();
        cpf.Valor.Should().Be(cpfValido);
    }

    [Fact]
    public void Criar_ComCpfInvalido_DeveLancarExcecao()
    {
        // Arrange
        var cpfInvalido = "12345678900";

        // Act
        Action act = () => new CPF(cpfInvalido);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*CPF inválido*");
    }

    [Fact]
    public void Criar_ComCpfFormatado_DeveRemoverFormatacao()
    {
        // Arrange
        var cpfFormatado = "529.982.247-25";

        // Act
        var cpf = new CPF(cpfFormatado);

        // Assert
        cpf.Valor.Should().Be("52998224725");
        cpf.Valor.Should().NotContain(".");
        cpf.Valor.Should().NotContain("-");
    }

    [Fact]
    public void Equals_ComCpfsIguais_DeveRetornarTrue()
    {
        // Arrange
        var cpf1 = new CPF("52998224725");
        var cpf2 = new CPF("529.982.247-25");

        // Act & Assert
        cpf1.Should().Be(cpf2);
        cpf1.GetHashCode().Should().Be(cpf2.GetHashCode());
    }

    [Fact]
    public void Equals_ComCpfsDiferentes_DeveRetornarFalse()
    {
        // Arrange
        var cpf1 = new CPF("52998224725");
        var cpf2 = new CPF("11144477735");

        // Act & Assert
        cpf1.Should().NotBe(cpf2);
    }

    [Fact]
    public void Criar_ComCpfVazio_DeveLancarExcecao()
    {
        // Arrange
        var cpfVazio = "";

        // Act
        Action act = () => new CPF(cpfVazio);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Criar_ComCpfNulo_DeveLancarExcecao()
    {
        // Arrange
        string? cpfNulo = null;

        // Act
        Action act = () => new CPF(cpfNulo!);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Criar_ComCpfTodosDigitosIguais_DeveLancarExcecao()
    {
        // Arrange
        var cpfInvalido = "11111111111";

        // Act
        Action act = () => new CPF(cpfInvalido);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Criar_ComCpfMenorQue11Digitos_DeveLancarExcecao()
    {
        // Arrange
        var cpfInvalido = "1234567890";

        // Act
        Action act = () => new CPF(cpfInvalido);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Criar_ComCpfMaiorQue11Digitos_DeveLancarExcecao()
    {
        // Arrange
        var cpfInvalido = "123456789012";

        // Act
        Action act = () => new CPF(cpfInvalido);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void ToString_DeveRetornarValorSemFormatacao()
    {
        // Arrange
        var cpf = new CPF("52998224725");

        // Act
        var resultado = cpf.ToString();

        // Assert
        resultado.Should().Be("52998224725");
    }
}
