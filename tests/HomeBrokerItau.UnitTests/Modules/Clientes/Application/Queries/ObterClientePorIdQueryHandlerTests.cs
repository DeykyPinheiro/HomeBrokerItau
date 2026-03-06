using FluentAssertions;
using HomeBrokerItau.Modules.Clientes.Application.DTOs;
using HomeBrokerItau.Modules.Clientes.Application.Interfaces;
using HomeBrokerItau.Modules.Clientes.Application.Queries.ObterClientePorId;
using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using HomeBrokerItau.UnitTests.TestHelpers;
using Moq;
using Xunit;

namespace HomeBrokerItau.UnitTests.Modules.Clientes.Application.Queries;

public class ObterClientePorIdQueryHandlerTests
{
    private readonly Mock<IClienteRepository> _clienteRepositoryMock;
    private readonly Mock<IContaGraficaRepository> _contaGraficaRepositoryMock;
    private readonly Mock<ICustodiaFilhoteRepository> _custodiaFilhoteRepositoryMock;
    private readonly ObterClientePorIdQueryHandler _handler;

    public ObterClientePorIdQueryHandlerTests()
    {
        _clienteRepositoryMock = new Mock<IClienteRepository>();
        _contaGraficaRepositoryMock = new Mock<IContaGraficaRepository>();
        _custodiaFilhoteRepositoryMock = new Mock<ICustodiaFilhoteRepository>();
        _handler = new ObterClientePorIdQueryHandler(
            _clienteRepositoryMock.Object,
            _contaGraficaRepositoryMock.Object,
            _custodiaFilhoteRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ComClienteExistente_DeveRetornarCliente()
    {
        // Arrange
        var clienteId = 1L;
        var cliente = FixtureFactory.CriarClienteValido();
        // Definir o ID do cliente para corresponder ao mock
        typeof(Cliente).GetProperty("Id")?.SetValue(cliente, clienteId);

        var contaGrafica = ContaGrafica.Criar(clienteId);
        var custodia = CustodiaFilhote.Criar(clienteId, contaGrafica.Id);

        _clienteRepositoryMock.Setup(x => x.ObterPorIdAsync(clienteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cliente);

        _contaGraficaRepositoryMock.Setup(x => x.ObterPorClienteIdAsync(clienteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(contaGrafica);

        _custodiaFilhoteRepositoryMock.Setup(x => x.ObterPorClienteIdAsync(clienteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(custodia);

        var query = new ObterClientePorIdQuery(clienteId);

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.Should().NotBeNull();
        resultado!.Id.Should().Be(cliente.Id);
        resultado.Nome.Should().Be(cliente.Nome);
        resultado.Cpf.Should().Be(cliente.Cpf.Valor);
        resultado.Email.Should().Be(cliente.Email.Endereco);
        resultado.ValorAporteMensal.Should().Be(cliente.ValorAporteMensal);
        resultado.Status.Should().Be(cliente.Status.ToString());
        resultado.ContaGrafica.Should().NotBeNull();
        resultado.Custodia.Should().NotBeNull();
    }

    [Fact]
    public async Task Handle_ComClienteInexistente_DeveRetornarNull()
    {
        // Arrange
        var clienteId = 999L;

        _clienteRepositoryMock.Setup(x => x.ObterPorIdAsync(clienteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Cliente?)null);

        var query = new ObterClientePorIdQuery(clienteId);

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.Should().BeNull();
    }

    [Fact]
    public async Task Handle_ComClienteSemContaGrafica_DeveRetornarClienteSemConta()
    {
        // Arrange
        var clienteId = 1L;
        var cliente = FixtureFactory.CriarClienteValido();
        typeof(Cliente).GetProperty("Id")?.SetValue(cliente, clienteId);
        var custodia = CustodiaFilhote.Criar(clienteId, 1L);

        _clienteRepositoryMock.Setup(x => x.ObterPorIdAsync(clienteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cliente);

        _contaGraficaRepositoryMock.Setup(x => x.ObterPorClienteIdAsync(clienteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ContaGrafica?)null);

        _custodiaFilhoteRepositoryMock.Setup(x => x.ObterPorClienteIdAsync(clienteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(custodia);

        var query = new ObterClientePorIdQuery(clienteId);

        // Act
        var resultado = await _handler.Handle(query, CancellationToken.None);

        // Assert
        resultado.Should().NotBeNull();
        resultado!.ContaGrafica.Should().BeNull();
        resultado.Custodia.Should().NotBeNull();
    }
}