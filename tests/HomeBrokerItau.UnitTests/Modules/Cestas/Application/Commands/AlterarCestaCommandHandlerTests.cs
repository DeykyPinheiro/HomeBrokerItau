using FluentAssertions;
using HomeBrokerItau.Modules.Cestas.Application.Commands.AlterarCesta;
using HomeBrokerItau.Modules.Cestas.Application.Interfaces;
using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Cestas.Domain.Events;
using HomeBrokerItau.UnitTests.TestHelpers;
using MediatR;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using AtivoCestaInputCmd = HomeBrokerItau.Modules.Cestas.Application.Commands.AlterarCesta.AtivoCestaInput;

namespace HomeBrokerItau.UnitTests.Modules.Cestas.Application.Commands;

public class AlterarCestaCommandHandlerTests
{
    private readonly Mock<ICestaRepository> _cestaRepositoryMock;
    private readonly Mock<IMediator> _mediatorMock;
    private readonly Mock<ILogger<AlterarCestaCommandHandler>> _loggerMock;
    private readonly AlterarCestaCommandHandler _handler;

    public AlterarCestaCommandHandlerTests()
    {
        _cestaRepositoryMock = new Mock<ICestaRepository>();
        _mediatorMock = new Mock<IMediator>();
        _loggerMock = new Mock<ILogger<AlterarCestaCommandHandler>>();
        _handler = new AlterarCestaCommandHandler(
            _cestaRepositoryMock.Object,
            _mediatorMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ComCestaAtivaExistente_DeveDesativarAnteriorECriarNova() // RN-017
    {
        // Arrange
        var cestaAtual = FixtureFactory.CriarCestaValida();
        var cestaAtualId = cestaAtual.Id;

        _cestaRepositoryMock.Setup(x => x.ObterCestaAtivaAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(cestaAtual);

        _cestaRepositoryMock.Setup(x => x.AtualizarAsync(It.IsAny<Cesta>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _cestaRepositoryMock.Setup(x => x.AdicionarAsync(It.IsAny<Cesta>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var command = new AlterarCestaCommand(
            "Nova Top Five",
            "Nova cesta de recomendação",
            new List<AtivoCestaInputCmd>
            {
                new("ABEV3", 25m, 1),
                new("RENT3", 25m, 2),
                new("ITUB4", 20m, 3),
                new("VALE3", 15m, 4),
                new("PETR4", 15m, 5)
            });

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsSuccess.Should().BeTrue();

        // Verificar que a cesta anterior foi desativada
        _cestaRepositoryMock.Verify(x => x.AtualizarAsync(
            It.Is<Cesta>(c => c.Id == cestaAtualId && !c.EstaAtiva),
            It.IsAny<CancellationToken>()), Times.Once);

        // Verificar que uma nova cesta foi criada
        _cestaRepositoryMock.Verify(x => x.AdicionarAsync(
            It.Is<Cesta>(c => c.Nome == "Nova Top Five" && c.EstaAtiva),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_QuandoNaoExisteCestaAtiva_DeveRetornarErro()
    {
        // Arrange
        _cestaRepositoryMock.Setup(x => x.ObterCestaAtivaAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((Cesta?)null);

        var command = new AlterarCestaCommand(
            "Nova Top Five",
            "Nova cesta de recomendação",
            new List<AtivoCestaInputCmd>
            {
                new("ABEV3", 25m, 1),
                new("RENT3", 25m, 2),
                new("ITUB4", 20m, 3),
                new("VALE3", 15m, 4),
                new("PETR4", 15m, 5)
            });

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("Não existe") && e.Contains("cesta ativa"));

        _cestaRepositoryMock.Verify(x => x.AtualizarAsync(It.IsAny<Cesta>(), It.IsAny<CancellationToken>()), Times.Never);
        _cestaRepositoryMock.Verify(x => x.AdicionarAsync(It.IsAny<Cesta>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_DevePublicarEventoCestaAlterada() // RN-019
    {
        // Arrange
        var cestaAtual = FixtureFactory.CriarCestaValida();
        var cestaAtualId = cestaAtual.Id;

        _cestaRepositoryMock.Setup(x => x.ObterCestaAtivaAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(cestaAtual);

        _cestaRepositoryMock.Setup(x => x.AtualizarAsync(It.IsAny<Cesta>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        Cesta? novaCesta = null;
        _cestaRepositoryMock.Setup(x => x.AdicionarAsync(It.IsAny<Cesta>(), It.IsAny<CancellationToken>()))
            .Callback<Cesta, CancellationToken>((c, _) => novaCesta = c)
            .Returns(Task.CompletedTask);

        var command = new AlterarCestaCommand(
            "Nova Top Five",
            "Nova cesta de recomendação",
            new List<AtivoCestaInputCmd>
            {
                new("ABEV3", 25m, 1),
                new("RENT3", 25m, 2),
                new("ITUB4", 20m, 3),
                new("VALE3", 15m, 4),
                new("PETR4", 15m, 5)
            });

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsSuccess.Should().BeTrue();

        // Verificar que o evento foi adicionado à nova cesta
        novaCesta.Should().NotBeNull();
        novaCesta!.DomainEvents.Should().ContainSingle();
        novaCesta.DomainEvents.First().Should().BeOfType<CestaAlteradaEvent>();

        var evento = (CestaAlteradaEvent)novaCesta.DomainEvents.First();
        evento.CestaAnteriorId.Should().Be(cestaAtualId);
    }

    [Fact]
    public async Task Handle_ComDadosInvalidos_DeveRetornarErroSemAlterar()
    {
        // Arrange
        var cestaAtual = FixtureFactory.CriarCestaValida();

        _cestaRepositoryMock.Setup(x => x.ObterCestaAtivaAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(cestaAtual);

        var command = new AlterarCestaCommand(
            "Nova Top Five",
            "Nova cesta de recomendação",
            new List<AtivoCestaInputCmd>
            {
                new("ABEV3", 25m, 1),
                new("RENT3", 25m, 2),
                new("ITUB4", 20m, 3),
                new("VALE3", 15m, 4)
                // Faltando o 5º ativo - só 4 ativos
            });

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("5") && e.Contains("ativos"));

        // Não deve ter alterado a cesta atual
        _cestaRepositoryMock.Verify(x => x.AtualizarAsync(It.IsAny<Cesta>(), It.IsAny<CancellationToken>()), Times.Never);
        _cestaRepositoryMock.Verify(x => x.AdicionarAsync(It.IsAny<Cesta>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_DevePreservarDataCriacaoDaNovaCesta()
    {
        // Arrange
        var cestaAtual = FixtureFactory.CriarCestaValida();

        _cestaRepositoryMock.Setup(x => x.ObterCestaAtivaAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(cestaAtual);

        _cestaRepositoryMock.Setup(x => x.AtualizarAsync(It.IsAny<Cesta>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        Cesta? novaCesta = null;
        _cestaRepositoryMock.Setup(x => x.AdicionarAsync(It.IsAny<Cesta>(), It.IsAny<CancellationToken>()))
            .Callback<Cesta, CancellationToken>((c, _) => novaCesta = c)
            .Returns(Task.CompletedTask);

        var command = new AlterarCestaCommand(
            "Nova Top Five",
            "Nova cesta de recomendação",
            new List<AtivoCestaInputCmd>
            {
                new("PETR4", 20m, 1),
                new("VALE3", 20m, 2),
                new("ITUB4", 20m, 3),
                new("BBDC4", 20m, 4),
                new("WEGE3", 20m, 5)
            });

        var antes = DateTime.UtcNow;

        // Act
        await _handler.Handle(command, CancellationToken.None);

        var depois = DateTime.UtcNow;

        // Assert
        novaCesta.Should().NotBeNull();
        novaCesta!.DataCriacao.Should().BeOnOrAfter(antes);
        novaCesta.DataCriacao.Should().BeOnOrBefore(depois);
    }
}
