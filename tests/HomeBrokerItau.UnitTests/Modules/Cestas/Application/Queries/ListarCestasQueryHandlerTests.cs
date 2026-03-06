using FluentAssertions;
using HomeBrokerItau.Modules.Cestas.Application.DTOs;
using HomeBrokerItau.Modules.Cestas.Application.Interfaces;
using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Cestas.Domain.Enums;
using HomeBrokerItau.UnitTests.TestHelpers;
using Moq;
using Xunit;

namespace HomeBrokerItau.UnitTests.Modules.Cestas.Application.Queries;

public class ListarCestasQueryHandlerTests
{
    private readonly Mock<ICestaRepository> _cestaRepositoryMock;
    private readonly HomeBrokerItau.Modules.Cestas.Application.Queries.ListarCestas.ListarCestasQueryHandler _handler;

    public ListarCestasQueryHandlerTests()
    {
        _cestaRepositoryMock = new Mock<ICestaRepository>();
        _handler = new HomeBrokerItau.Modules.Cestas.Application.Queries.ListarCestas.ListarCestasQueryHandler(_cestaRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_DeveRetornarListaPaginada()
    {
        // Arrange
        var cestas = new List<Cesta>
        {
            Cesta.Criar("Cesta 1", "Desc 1", FixtureFactory.CriarAtivosCestaDomainValidos()).Value!,
            Cesta.Criar("Cesta 2", "Desc 2", FixtureFactory.CriarAtivosCestaDomainValidos()).Value!,
            Cesta.Criar("Cesta 3", "Desc 3", FixtureFactory.CriarAtivosCestaDomainValidos()).Value!
        };

        _cestaRepositoryMock.Setup(x => x.ListarPaginadoAsync(
                1, 10, null, null, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync((cestas, cestas.Count));

        var query = new HomeBrokerItau.Modules.Cestas.Application.Queries.ListarCestas.ListarCestasQuery(
            PageNumber: 1, PageSize: 10);

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.Should().NotBeNull();
        resultado.Items.Should().HaveCount(3);
        resultado.PageNumber.Should().Be(1);
        resultado.PageSize.Should().Be(10);
        resultado.TotalCount.Should().Be(3);
        resultado.TotalPages.Should().Be(1);
        resultado.HasPreviousPage.Should().BeFalse();
        resultado.HasNextPage.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ComFiltroStatus_DeveFiltrarCorretamente()
    {
        // Arrange
        var cestas = new List<Cesta>
        {
            Cesta.Criar("Cesta Ativa", "Desc", FixtureFactory.CriarAtivosCestaDomainValidos()).Value!
        };

        _cestaRepositoryMock.Setup(x => x.ListarPaginadoAsync(
                1, 10, StatusCesta.Ativa, null, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync((cestas, cestas.Count));

        var query = new HomeBrokerItau.Modules.Cestas.Application.Queries.ListarCestas.ListarCestasQuery(
            PageNumber: 1, PageSize: 10, Status: "Ativa");

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.Should().NotBeNull();
        resultado.Items.Should().HaveCount(1);
        resultado.Items.First().Status.Should().Be(StatusCesta.Ativa.ToString());
    }

    [Fact]
    public async Task Handle_ComFiltroNome_DeveFiltrarCorretamente()
    {
        // Arrange
        var cestas = new List<Cesta>
        {
            Cesta.Criar("Top Five", "Desc", FixtureFactory.CriarAtivosCestaDomainValidos()).Value!
        };

        _cestaRepositoryMock.Setup(x => x.ListarPaginadoAsync(
                1, 10, null, "Top", null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync((cestas, cestas.Count));

        var query = new HomeBrokerItau.Modules.Cestas.Application.Queries.ListarCestas.ListarCestasQuery(
            PageNumber: 1, PageSize: 10, Nome: "Top");

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.Should().NotBeNull();
        resultado.Items.Should().HaveCount(1);
        resultado.Items.First().Nome.Should().Contain("Top");
    }

    [Fact]
    public async Task Handle_ComPaginacaoMultipla_DeveRetornarPaginaCorreta()
    {
        // Arrange
        var todasCestas = new List<Cesta>();
        for (int i = 0; i < 25; i++)
        {
            todasCestas.Add(Cesta.Criar($"Cesta {i}", $"Desc {i}", FixtureFactory.CriarAtivosCestaDomainValidos()).Value!);
        }

        var cestasPagina2 = todasCestas.Skip(10).Take(10).ToList();

        _cestaRepositoryMock.Setup(x => x.ListarPaginadoAsync(
                2, 10, null, null, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync((cestasPagina2, todasCestas.Count));

        var query = new HomeBrokerItau.Modules.Cestas.Application.Queries.ListarCestas.ListarCestasQuery(
            PageNumber: 2, PageSize: 10);

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.Should().NotBeNull();
        resultado.Items.Should().HaveCount(10);
        resultado.PageNumber.Should().Be(2);
        resultado.TotalCount.Should().Be(25);
        resultado.TotalPages.Should().Be(3);
        resultado.HasPreviousPage.Should().BeTrue();
        resultado.HasNextPage.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ComStatusInvalido_DeveIgnorarFiltroStatus()
    {
        // Arrange
        var cestas = new List<Cesta>
        {
            Cesta.Criar("Cesta 1", "Desc", FixtureFactory.CriarAtivosCestaDomainValidos()).Value!
        };

        _cestaRepositoryMock.Setup(x => x.ListarPaginadoAsync(
                1, 10, null, null, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync((cestas, cestas.Count));

        var query = new HomeBrokerItau.Modules.Cestas.Application.Queries.ListarCestas.ListarCestasQuery(
            PageNumber: 1, PageSize: 10, Status: "StatusInvalido");

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.Should().NotBeNull();
        _cestaRepositoryMock.Verify(x => x.ListarPaginadoAsync(
            1, 10, null, null, null, null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DeveMapearQuantidadeDeAtivos()
    {
        // Arrange
        var cesta = Cesta.Criar("Cesta Teste", "Desc", FixtureFactory.CriarAtivosCestaDomainValidos()).Value!;

        _cestaRepositoryMock.Setup(x => x.ListarPaginadoAsync(
                1, 10, null, null, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<Cesta> { cesta }, 1));

        var query = new HomeBrokerItau.Modules.Cestas.Application.Queries.ListarCestas.ListarCestasQuery();

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.Should().NotBeNull();
        resultado.Items.Should().HaveCount(1);
        resultado.Items.First().QuantidadeAtivos.Should().Be(5);
    }
}