using FluentAssertions;
using HomeBrokerItau.Modules.Cestas.Application.DTOs;
using HomeBrokerItau.Modules.Cestas.Application.Interfaces;
using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Cestas.Domain.Enums;
using HomeBrokerItau.UnitTests.TestHelpers;
using Moq;
using Xunit;

namespace HomeBrokerItau.UnitTests.Modules.Cestas.Application.Queries;

public class ObterHistoricoCestasQueryHandlerTests
{
    private readonly Mock<ICestaRepository> _cestaRepositoryMock;
    private readonly HomeBrokerItau.Modules.Cestas.Application.Queries.ObterHistoricoCestas.ObterHistoricoCestasQueryHandler _handler;

    public ObterHistoricoCestasQueryHandlerTests()
    {
        _cestaRepositoryMock = new Mock<ICestaRepository>();
        _handler = new HomeBrokerItau.Modules.Cestas.Application.Queries.ObterHistoricoCestas.ObterHistoricoCestasQueryHandler(_cestaRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_DeveRetornarTodasCestasOrdenadasPorData()
    {
        // Arrange
        var cesta1 = Cesta.Criar("Cesta 1", "Descrição 1", FixtureFactory.CriarAtivosCestaDomainValidos()).Value!;
        cesta1.GetType().GetProperty("DataCriacao")!.SetValue(cesta1, DateTime.UtcNow.AddDays(-2));

        var cesta2 = Cesta.Criar("Cesta 2", "Descrição 2", FixtureFactory.CriarAtivosCestaDomainValidos()).Value!;
        cesta2.GetType().GetProperty("DataCriacao")!.SetValue(cesta2, DateTime.UtcNow.AddDays(-1));

        var cesta3 = Cesta.Criar("Cesta 3", "Descrição 3", FixtureFactory.CriarAtivosCestaDomainValidos()).Value!;
        cesta3.GetType().GetProperty("DataCriacao")!.SetValue(cesta3, DateTime.UtcNow);

        var cestas = new List<Cesta> { cesta1, cesta2, cesta3 };

        _cestaRepositoryMock.Setup(x => x.ListarTodasAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(cestas);

        var query = new HomeBrokerItau.Modules.Cestas.Application.Queries.ObterHistoricoCestas.ObterHistoricoCestasQuery();

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.Should().NotBeNull();
        resultado.Should().HaveCount(3);
        resultado.Should().BeInDescendingOrder(c => c.DataCriacao);
    }

    [Fact]
    public async Task Handle_DeveIncluirCestasAtivasEDesativadas()
    {
        // Arrange
        var cestaAtiva = Cesta.Criar("Cesta Ativa", "Descrição", FixtureFactory.CriarAtivosCestaDomainValidos()).Value!;

        var cestaDesativada = Cesta.Criar("Cesta Desativada", "Descrição", FixtureFactory.CriarAtivosCestaDomainValidos()).Value!;
        cestaDesativada.Desativar();

        var cestas = new List<Cesta> { cestaAtiva, cestaDesativada };

        _cestaRepositoryMock.Setup(x => x.ListarTodasAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(cestas);

        var query = new HomeBrokerItau.Modules.Cestas.Application.Queries.ObterHistoricoCestas.ObterHistoricoCestasQuery();

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.Should().NotBeNull();
        resultado.Should().HaveCount(2);
        resultado.Should().Contain(c => c.Status == StatusCesta.Ativa.ToString());
        resultado.Should().Contain(c => c.Status == StatusCesta.Desativada.ToString());
    }

    [Fact]
    public async Task Handle_QuandoNaoExistemCestas_DeveRetornarListaVazia()
    {
        // Arrange
        _cestaRepositoryMock.Setup(x => x.ListarTodasAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Cesta>());

        var query = new HomeBrokerItau.Modules.Cestas.Application.Queries.ObterHistoricoCestas.ObterHistoricoCestasQuery();

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.Should().NotBeNull();
        resultado.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_DeveMapearQuantidadeDeAtivos()
    {
        // Arrange
        var cesta = Cesta.Criar("Cesta Teste", "Descrição", FixtureFactory.CriarAtivosCestaDomainValidos()).Value!;

        _cestaRepositoryMock.Setup(x => x.ListarTodasAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Cesta> { cesta });

        var query = new HomeBrokerItau.Modules.Cestas.Application.Queries.ObterHistoricoCestas.ObterHistoricoCestasQuery();

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.Should().NotBeNull();
        resultado.Should().HaveCount(1);
        resultado.First().QuantidadeAtivos.Should().Be(5);
    }
}