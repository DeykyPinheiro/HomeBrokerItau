using FluentAssertions;
using HomeBrokerItau.Modules.Cestas.Application.DTOs;
using HomeBrokerItau.Modules.Cestas.Application.Interfaces;
using HomeBrokerItau.Modules.Cestas.Application.Queries.ObterCestaAtiva;
using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.UnitTests.TestHelpers;
using Moq;
using Xunit;

namespace HomeBrokerItau.UnitTests.Modules.Cestas.Application.Queries;

public class ObterCestaAtivaQueryHandlerTests
{
    private readonly Mock<ICestaRepository> _cestaRepositoryMock;
    private readonly ObterCestaAtivaQueryHandler _handler;

    public ObterCestaAtivaQueryHandlerTests()
    {
        _cestaRepositoryMock = new Mock<ICestaRepository>();
        _handler = new ObterCestaAtivaQueryHandler(_cestaRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_QuandoExisteCestaAtiva_DeveRetornarCestaComAtivos()
    {
        // Arrange
        var cesta = FixtureFactory.CriarCestaValida();

        _cestaRepositoryMock.Setup(x => x.ObterCestaAtivaAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(cesta);

        var query = new HomeBrokerItau.Modules.Cestas.Application.Queries.ObterCestaAtiva.ObterCestaAtivaQuery();

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.Should().NotBeNull();
        resultado!.Id.Should().Be(cesta.Id);
        resultado.Nome.Should().Be(cesta.Nome);
        resultado.Status.Should().Be(cesta.Status.ToString());
        resultado.Ativos.Should().HaveCount(5);
        resultado.Ativos.Should().BeInAscendingOrder(a => a.Ordem);
    }

    [Fact]
    public async Task Handle_QuandoNaoExisteCestaAtiva_DeveRetornarNull()
    {
        // Arrange
        _cestaRepositoryMock.Setup(x => x.ObterCestaAtivaAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((Cesta?)null);

        var query = new HomeBrokerItau.Modules.Cestas.Application.Queries.ObterCestaAtiva.ObterCestaAtivaQuery();

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.Should().BeNull();
    }

    [Fact]
    public async Task Handle_DeveMapearAtivosCorretamente()
    {
        // Arrange
        var cesta = FixtureFactory.CriarCestaValida();

        _cestaRepositoryMock.Setup(x => x.ObterCestaAtivaAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(cesta);

        var query = new HomeBrokerItau.Modules.Cestas.Application.Queries.ObterCestaAtiva.ObterCestaAtivaQuery();

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.Should().NotBeNull();
        resultado!.Ativos.Should().HaveCount(5);

        var primeiroAtivo = resultado.Ativos.First();
        primeiroAtivo.Ticker.Should().NotBeNullOrEmpty();
        primeiroAtivo.Percentual.Should().BeGreaterThan(0);
        primeiroAtivo.Ordem.Should().BeGreaterThan(0);
    }
}