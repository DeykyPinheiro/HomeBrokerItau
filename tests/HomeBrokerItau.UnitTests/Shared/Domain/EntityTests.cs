using FluentAssertions;
using HomeBrokerItau.Modules.BuildingBlocks.Domain;
using Xunit;

namespace HomeBrokerItau.UnitTests.Shared.Domain;

public class EntityTests
{
    private class TestEntity : Entity
    {
        public string Nome { get; set; } = string.Empty;

        public void ExporSetUpdatedAt()
        {
            SetUpdatedAt();
        }
    }

    private class TestDomainEvent : DomainEvent
    {
        public string Mensagem { get; set; } = string.Empty;
    }

    [Fact]
    public void AddDomainEvent_DeveAdicionarEventoNaLista()
    {
        // Arrange
        var entity = new TestEntity { Nome = "Teste" };
        var evento = new TestDomainEvent { Mensagem = "Evento de teste" };

        // Act
        entity.AddDomainEvent(evento);

        // Assert
        entity.DomainEvents.Should().ContainSingle();
        entity.DomainEvents.First().Should().Be(evento);
    }

    [Fact]
    public void AddDomainEvent_MultiplosEventos_DeveAdicionarTodosNaLista()
    {
        // Arrange
        var entity = new TestEntity { Nome = "Teste" };
        var evento1 = new TestDomainEvent { Mensagem = "Evento 1" };
        var evento2 = new TestDomainEvent { Mensagem = "Evento 2" };

        // Act
        entity.AddDomainEvent(evento1);
        entity.AddDomainEvent(evento2);

        // Assert
        entity.DomainEvents.Should().HaveCount(2);
        entity.DomainEvents.Should().Contain(evento1);
        entity.DomainEvents.Should().Contain(evento2);
    }

    [Fact]
    public void ClearDomainEvents_DeveLimparListaDeEventos()
    {
        // Arrange
        var entity = new TestEntity { Nome = "Teste" };
        entity.AddDomainEvent(new TestDomainEvent { Mensagem = "Evento 1" });
        entity.AddDomainEvent(new TestDomainEvent { Mensagem = "Evento 2" });

        // Act
        entity.ClearDomainEvents();

        // Assert
        entity.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void SetUpdatedAt_DeveAtualizarDataDeAtualizacao()
    {
        // Arrange
        var entity = new TestEntity { Nome = "Teste" };
        var dataCriacaoOriginal = entity.CreatedAt;
        var dataAtualizacaoOriginal = entity.UpdatedAt;

        // Esperar um pouco para garantir diferença de tempo
        Thread.Sleep(10);

        // Act
        entity.ExporSetUpdatedAt();

        // Assert
        entity.UpdatedAt.Should().BeAfter(dataAtualizacaoOriginal);
        entity.CreatedAt.Should().Be(dataCriacaoOriginal); // CreatedAt não deve mudar
    }

    [Fact]
    public void Construtor_DeveDefinirCreatedAtEUUpdatedAt()
    {
        // Arrange & Act
        var antes = DateTime.UtcNow;
        var entity = new TestEntity { Nome = "Teste" };
        var depois = DateTime.UtcNow;

        // Assert
        entity.CreatedAt.Should().BeOnOrAfter(antes);
        entity.CreatedAt.Should().BeOnOrBefore(depois);
        entity.UpdatedAt.Should().BeOnOrAfter(antes);
        entity.UpdatedAt.Should().BeOnOrBefore(depois);
    }

    [Fact]
    public void Id_DeveSerZeroPorPadrao()
    {
        // Arrange & Act
        var entity = new TestEntity { Nome = "Teste" };

        // Assert
        entity.Id.Should().Be(0);
    }

    [Fact]
    public void DomainEvents_DeveRetornarListaSomenteLeitura()
    {
        // Arrange
        var entity = new TestEntity { Nome = "Teste" };

        // Act
        var eventos = entity.DomainEvents;

        // Assert
        eventos.Should().NotBeNull();
        // Não deve ser possível adicionar diretamente à coleção retornada
        eventos.GetType().Name.Should().Contain("ReadOnly");
    }

    [Fact]
    public void DomainEvent_Constructor_DeveGerarIdUnico()
    {
        // Arrange & Act
        var evento1 = new TestDomainEvent();
        var evento2 = new TestDomainEvent();

        // Assert
        evento1.Id.Should().NotBe(Guid.Empty);
        evento1.Id.Should().NotBe(evento2.Id);
    }

    [Fact]
    public void DomainEvent_Constructor_DeveDefinirOccurredOn()
    {
        // Arrange & Act
        var antes = DateTime.UtcNow;
        var evento = new TestDomainEvent();
        var depois = DateTime.UtcNow;

        // Assert
        evento.OccurredOn.Should().BeOnOrAfter(antes);
        evento.OccurredOn.Should().BeOnOrBefore(depois);
    }
}
