using FluentAssertions;
using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using Xunit;

namespace HomeBrokerItau.UnitTests.Modules.Clientes.Domain.Entities;

public class CustodiaFilhoteTests
{
    [Fact]
    public void Criar_ComClienteIdEContaGraficaIdValidos_DeveCriarCustodiaFilhote()
    {
        // Arrange
        var clienteId = 1L;
        var contaGraficaId = 2L;

        // Act
        var custodia = CustodiaFilhote.Criar(clienteId, contaGraficaId);

        // Assert
        custodia.Should().NotBeNull();
        custodia.ClienteId.Should().Be(clienteId);
        custodia.ContaGraficaId.Should().Be(contaGraficaId);
        custodia.Saldo.Should().Be(0m);
    }

    [Fact]
    public void Criar_DeveIniciarComSaldoZero()
    {
        // Arrange
        var clienteId = 1L;
        var contaGraficaId = 2L;

        // Act
        var custodia = CustodiaFilhote.Criar(clienteId, contaGraficaId);

        // Assert
        custodia.Saldo.Should().Be(0m);
    }
}