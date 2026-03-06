using FluentAssertions;
using HomeBrokerItau.Modules.Clientes.Application.DTOs;
using HomeBrokerItau.Modules.Clientes.Application.Interfaces;
using HomeBrokerItau.Modules.Clientes.Application.Queries.ListarClientes;
using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using HomeBrokerItau.UnitTests.TestHelpers;
using Moq;
using Xunit;

namespace HomeBrokerItau.UnitTests.Modules.Clientes.Application.Queries;

public class ListarClientesQueryHandlerTests
{
    private readonly Mock<IClienteRepository> _clienteRepositoryMock;
    private readonly ListarClientesQueryHandler _handler;

    public ListarClientesQueryHandlerTests()
    {
        _clienteRepositoryMock = new Mock<IClienteRepository>();
        _handler = new ListarClientesQueryHandler(_clienteRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_DeveRetornarListaPaginada()
    {
        // Arrange
        var clientes = new List<Cliente>
        {
            FixtureFactory.CriarClienteValido(),
            FixtureFactory.CriarClienteValido(),
            FixtureFactory.CriarClienteValido()
        };

        _clienteRepositoryMock.Setup(x => x.ListarAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(clientes);

        _clienteRepositoryMock.Setup(x => x.ContarAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(clientes.Count);

        var query = new ListarClientesQuery(Page: 1, PageSize: 10);

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.Should().NotBeNull();
        resultado.Items.Should().HaveCount(3);
        resultado.Page.Should().Be(1);
        resultado.PageSize.Should().Be(10);
        resultado.TotalCount.Should().Be(3);
        resultado.TotalPages.Should().Be(1);
        resultado.HasPreviousPage.Should().BeFalse();
        resultado.HasNextPage.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ComFiltroAtivo_DeveRetornarApenasAtivos()
    {
        // Arrange
        var clientesAtivos = new List<Cliente>
        {
            FixtureFactory.CriarClienteValido(),
            FixtureFactory.CriarClienteValido()
        };

        _clienteRepositoryMock.Setup(x => x.ListarPorStatusAsync("Ativo", 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(clientesAtivos);

        _clienteRepositoryMock.Setup(x => x.ContarAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(clientesAtivos.Count);

        var query = new ListarClientesQuery(Status: "Ativo", Page: 1, PageSize: 10);

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.Should().NotBeNull();
        resultado.Items.Should().HaveCount(2);
        resultado.Items.All(c => c.Status == "Ativo").Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ComPaginacao_DeveRetornarPaginaCorreta()
    {
        // Arrange
        var todosClientes = new List<Cliente>();
        for (int i = 0; i < 25; i++)
        {
            todosClientes.Add(FixtureFactory.CriarClienteValido());
        }

        var clientesPagina2 = todosClientes.Skip(10).Take(10).ToList();

        _clienteRepositoryMock.Setup(x => x.ListarAsync(2, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(clientesPagina2);

        _clienteRepositoryMock.Setup(x => x.ContarAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(todosClientes.Count);

        var query = new ListarClientesQuery(Page: 2, PageSize: 10);

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.Should().NotBeNull();
        resultado.Items.Should().HaveCount(10);
        resultado.Page.Should().Be(2);
        resultado.TotalCount.Should().Be(25);
        resultado.TotalPages.Should().Be(3);
        resultado.HasPreviousPage.Should().BeTrue();
        resultado.HasNextPage.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_SemFiltro_DeveChamarListarAsync()
    {
        // Arrange
        var clientes = new List<Cliente> { FixtureFactory.CriarClienteValido() };

        _clienteRepositoryMock.Setup(x => x.ListarAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(clientes);

        _clienteRepositoryMock.Setup(x => x.ContarAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var query = new ListarClientesQuery();

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _clienteRepositoryMock.Verify(x => x.ListarAsync(1, 10, It.IsAny<CancellationToken>()), Times.Once);
        _clienteRepositoryMock.Verify(x => x.ListarPorStatusAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ComFiltro_DeveChamarListarPorStatusAsync()
    {
        // Arrange
        var clientes = new List<Cliente> { FixtureFactory.CriarClienteValido() };

        _clienteRepositoryMock.Setup(x => x.ListarPorStatusAsync("Ativo", 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(clientes);

        _clienteRepositoryMock.Setup(x => x.ContarAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var query = new ListarClientesQuery(Status: "Ativo");

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _clienteRepositoryMock.Verify(x => x.ListarPorStatusAsync("Ativo", 1, 10, It.IsAny<CancellationToken>()), Times.Once);
        _clienteRepositoryMock.Verify(x => x.ListarAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}