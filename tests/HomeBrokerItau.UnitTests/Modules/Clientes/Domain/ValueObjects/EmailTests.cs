using FluentAssertions;
using HomeBrokerItau.Modules.BuildingBlocks.Domain.ValueObjects;
using Xunit;

namespace HomeBrokerItau.UnitTests.Modules.Clientes.Domain.ValueObjects;

public class EmailTests
{
    [Fact]
    public void Criar_ComEmailValido_DeveCriarInstancia()
    {
        // Arrange
        var emailValido = "joao.silva@email.com";

        // Act
        var email = new Email(emailValido);

        // Assert
        email.Should().NotBeNull();
        email.Endereco.Should().Be(emailValido);
    }

    [Fact]
    public void Criar_ComEmailInvalido_DeveLancarExcecao()
    {
        // Arrange
        var emailInvalido = "email-invalido";

        // Act
        Action act = () => new Email(emailInvalido);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*email*");
    }

    [Fact]
    public void Equals_ComEmailsIguais_DeveRetornarTrue()
    {
        // Arrange
        var email1 = new Email("joao.silva@email.com");
        var email2 = new Email("joao.silva@email.com");

        // Act & Assert
        email1.Should().Be(email2);
        email1.GetHashCode().Should().Be(email2.GetHashCode());
    }

    [Fact]
    public void Equals_ComEmailsDiferentes_DeveRetornarFalse()
    {
        // Arrange
        var email1 = new Email("joao@email.com");
        var email2 = new Email("maria@email.com");

        // Act & Assert
        email1.Should().NotBe(email2);
    }

    [Fact]
    public void Criar_ComEmailVazio_DeveLancarExcecao()
    {
        // Arrange
        var emailVazio = "";

        // Act
        Action act = () => new Email(emailVazio);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Criar_ComEmailNulo_DeveLancarExcecao()
    {
        // Arrange
        string? emailNulo = null;

        // Act
        Action act = () => new Email(emailNulo!);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Criar_ComEmailMaiusculas_DeveNormalizarParaMinusculas()
    {
        // Arrange
        var emailMaiusculas = "JOAO.SILVA@EMAIL.COM";

        // Act
        var email = new Email(emailMaiusculas);

        // Assert
        email.Endereco.Should().Be("joao.silva@email.com");
    }

    [Fact]
    public void Criar_ComEmailMisto_DeveNormalizarParaMinusculas()
    {
        // Arrange
        var emailMisto = "JoAo.SiLvA@EmAiL.cOm";

        // Act
        var email = new Email(emailMisto);

        // Assert
        email.Endereco.Should().Be("joao.silva@email.com");
    }

    [Fact]
    public void Criar_ComEmailComEspacos_DeveLancarExcecao()
    {
        // Arrange
        var emailComEspacos = "joao silva@email.com";

        // Act
        Action act = () => new Email(emailComEspacos);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void ToString_DeveRetornarEndereco()
    {
        // Arrange
        var email = new Email("joao.silva@email.com");

        // Act
        var resultado = email.ToString();

        // Assert
        resultado.Should().Be("joao.silva@email.com");
    }

    [Theory]
    [InlineData("usuario@dominio.com")]
    [InlineData("nome.sobrenome@empresa.com.br")]
    [InlineData("user+tag@example.com")]
    [InlineData("user123@test.org")]
    public void Criar_ComEmailsValidosVariados_DeveCriarInstancia(string emailValido)
    {
        // Act
        var email = new Email(emailValido);

        // Assert
        email.Should().NotBeNull();
        email.Endereco.Should().Be(emailValido.ToLowerInvariant());
    }
}
