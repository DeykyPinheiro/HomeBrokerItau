using FluentAssertions;
using HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta;
using HomeBrokerItau.Modules.Cestas.Application.Interfaces;
using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Cestas.Domain.Enums;
using HomeBrokerItau.UnitTests.TestHelpers;
using Moq;
using Xunit;
using AtivoCestaInputCmd = HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta.AtivoCestaInput;

namespace HomeBrokerItau.UnitTests.Modules.Cestas.Application.Commands;

public class CadastrarCestaCommandHandlerTests
{
    private readonly Mock<ICestaRepository> _cestaRepositoryMock;
    private readonly CadastrarCestaCommandHandler _handler;

    public CadastrarCestaCommandHandlerTests()
    {
        _cestaRepositoryMock = new Mock<ICestaRepository>();
        _handler = new CadastrarCestaCommandHandler(_cestaRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ComDadosValidos_DeveCriarCestaAtiva()
    {
        // Arrange
        var command = FixtureFactory.CriarCadastrarCestaCommandValido();

        _cestaRepositoryMock.Setup(x => x.ExisteCestaAtivaAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        Cesta? cestaSalva = null;
        _cestaRepositoryMock.Setup(x => x.AdicionarAsync(It.IsAny<Cesta>(), It.IsAny<CancellationToken>()))
            .Callback<Cesta, CancellationToken>((c, _) => cestaSalva = c)
            .Returns(Task.CompletedTask);

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        resultado.Value.Should().NotBeNull();
        resultado.Value!.Nome.Should().Be(command.Nome);
        resultado.Value.Status.Should().Be(StatusCesta.Ativa.ToString());
        resultado.Value.Ativos.Should().HaveCount(5);

        _cestaRepositoryMock.Verify(x => x.AdicionarAsync(It.IsAny<Cesta>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_QuandoJaExisteCestaAtiva_DeveRetornarErro() // RN-018
    {
        // Arrange
        var command = FixtureFactory.CriarCadastrarCestaCommandValido();

        _cestaRepositoryMock.Setup(x => x.ExisteCestaAtivaAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("Já existe") && e.Contains("cesta ativa"));
        _cestaRepositoryMock.Verify(x => x.AdicionarAsync(It.IsAny<Cesta>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Com4Ativos_DeveRetornarErro() // RN-014
    {
        // Arrange
        var command = new CadastrarCestaCommand(
            "Top Five Itaú",
            "Cesta inválida",
            new List<AtivoCestaInputCmd>
            {
                new("PETR4", 25m, 1),
                new("VALE3", 25m, 2),
                new("ITUB4", 25m, 3),
                new("BBDC4", 25m, 4)
            });

        _cestaRepositoryMock.Setup(x => x.ExisteCestaAtivaAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("5") && e.Contains("ativos"));
    }

    [Fact]
    public async Task Handle_ComSomaDiferenteDe100_DeveRetornarErro() // RN-015
    {
        // Arrange
        var command = new CadastrarCestaCommand(
            "Top Five Itaú",
            "Cesta inválida",
            new List<AtivoCestaInputCmd>
            {
                new("PETR4", 30m, 1),
                new("VALE3", 30m, 2),
                new("ITUB4", 20m, 3),
                new("BBDC4", 10m, 4),
                new("WEGE3", 5m, 5)
            });

        _cestaRepositoryMock.Setup(x => x.ExisteCestaAtivaAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("100%") || e.Contains("100"));
    }

    [Fact]
    public async Task Handle_DeveChamarRepositoryAdicionar()
    {
        // Arrange
        var command = FixtureFactory.CriarCadastrarCestaCommandValido();

        _cestaRepositoryMock.Setup(x => x.ExisteCestaAtivaAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _cestaRepositoryMock.Setup(x => x.AdicionarAsync(It.IsAny<Cesta>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _cestaRepositoryMock.Verify(x => x.AdicionarAsync(
            It.Is<Cesta>(c =>
                c.Nome == command.Nome &&
                c.Ativos.Count == 5 &&
                c.Status == StatusCesta.Ativa),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DeveRetornarAtivosOrdenadosPorOrdem()
    {
        // Arrange
        var command = new CadastrarCestaCommand(
            "Top Five Itaú",
            "Cesta de recomendação",
            new List<AtivoCestaInputCmd>
            {
                new("WEGE3", 20m, 5),
                new("BBDC4", 20m, 4),
                new("ITUB4", 20m, 3),
                new("VALE3", 20m, 2),
                new("PETR4", 20m, 1)
            });

        _cestaRepositoryMock.Setup(x => x.ExisteCestaAtivaAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _cestaRepositoryMock.Setup(x => x.AdicionarAsync(It.IsAny<Cesta>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        resultado.Value!.Ativos.Should().HaveCount(5);
        // Verificar se os ativos estão na ordem correta
        resultado.Value.Ativos[0].Ticker.Should().Be("PETR4");
        resultado.Value.Ativos[0].Ordem.Should().Be(1);
        resultado.Value.Ativos[4].Ticker.Should().Be("WEGE3");
        resultado.Value.Ativos[4].Ordem.Should().Be(5);
    }
}
