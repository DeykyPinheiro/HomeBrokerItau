using FluentAssertions;
using HomeBrokerItau.Modules.Cestas.Domain.Events;
using Xunit;

namespace HomeBrokerItau.UnitTests.Modules.Cestas.Domain.Events;

public class CestaAlteradaEventTests
{
    [Fact]
    public void Criar_ComIdsValidos_DeveCriarEvento()
    {
        // Arrange
        var cestaAnteriorId = 1L;
        var novaCestaId = 2L;

        // Act
        var evento = new CestaAlteradaEvent(cestaAnteriorId, novaCestaId);

        // Assert
        evento.Should().NotBeNull();
        evento.CestaAnteriorId.Should().Be(cestaAnteriorId);
        evento.NovaCestaId.Should().Be(novaCestaId);
        evento.DataAlteracao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Criar_DeveGerarIdUnico()
    {
        // Arrange & Act
        var evento1 = new CestaAlteradaEvent(1L, 2L);
        var evento2 = new CestaAlteradaEvent(1L, 2L);

        // Assert
        evento1.Id.Should().NotBe(evento2.Id);
    }

    [Fact]
    public void Criar_DeveDefinirOccurredOn()
    {
        // Arrange & Act
        var antes = DateTime.UtcNow;
        var evento = new CestaAlteradaEvent(1L, 2L);
        var depois = DateTime.UtcNow;

        // Assert
        evento.OccurredOn.Should().BeOnOrAfter(antes);
        evento.OccurredOn.Should().BeOnOrBefore(depois);
    }

    [Fact]
    public void Criar_ComCestaAnteriorIdZero_DeveCriarEvento()
    {
        // Arrange
        var cestaAnteriorId = 0L;
        var novaCestaId = 2L;

        // Act
        var evento = new CestaAlteradaEvent(cestaAnteriorId, novaCestaId);

        // Assert
        evento.CestaAnteriorId.Should().Be(0L);
        evento.NovaCestaId.Should().Be(novaCestaId);
    }

    [Fact]
    public void Criar_ComMesmoId_DeveCriarEvento()
    {
        // Arrange
        var cestaId = 1L;

        // Act
        var evento = new CestaAlteradaEvent(cestaId, cestaId);

        // Assert
        evento.CestaAnteriorId.Should().Be(cestaId);
        evento.NovaCestaId.Should().Be(cestaId);
    }
}
