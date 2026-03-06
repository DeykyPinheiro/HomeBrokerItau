using FluentAssertions;
using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using Xunit;

namespace HomeBrokerItau.UnitTests.Modules.Clientes.Domain.Entities;

public class ContaGraficaTests
{
    [Fact]
    public void Criar_ComClienteIdValido_DeveCriarContaGrafica()
    {
        // Arrange
        var clienteId = 1L;

        // Act
        var contaGrafica = ContaGrafica.Criar(clienteId);

        // Assert
        contaGrafica.Should().NotBeNull();
        contaGrafica.ClienteId.Should().Be(clienteId);
        contaGrafica.NumeroConta.Should().NotBeNullOrEmpty();
        contaGrafica.Digito.Should().NotBeNullOrEmpty();
        contaGrafica.DataAbertura.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Criar_DeveGerarNumeroContaUnico()
    {
        // Arrange & Act
        var conta1 = ContaGrafica.Criar(1L);
        var conta2 = ContaGrafica.Criar(2L);

        // Assert
        conta1.NumeroConta.Should().NotBe(conta2.NumeroConta);
    }

    [Fact]
    public void Criar_DeveGerarDigitoValido()
    {
        // Arrange
        var clienteId = 1L;

        // Act
        var contaGrafica = ContaGrafica.Criar(clienteId);

        // Assert
        contaGrafica.Digito.Should().NotBeNullOrEmpty();
        contaGrafica.Digito.Length.Should().Be(1);
    }
}
