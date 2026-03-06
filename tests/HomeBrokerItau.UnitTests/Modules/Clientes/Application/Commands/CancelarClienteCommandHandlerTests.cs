using FluentAssertions;
using HomeBrokerItau.Modules.Clientes.Application.Commands.Cancelamento;
using HomeBrokerItau.Modules.Clientes.Application.Interfaces;
using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using HomeBrokerItau.Modules.Clientes.Domain.Enums;
using HomeBrokerItau.UnitTests.TestHelpers;
using Moq;
using Xunit;

namespace HomeBrokerItau.UnitTests.Modules.Clientes.Application.Commands;

public class CancelarClienteCommandHandlerTests
{
    private readonly Mock<IClienteRepository> _clienteRepositoryMock;
    private readonly CancelarClienteCommandHandler _handler;

    public CancelarClienteCommandHandlerTests()
    {
        _clienteRepositoryMock = new Mock<IClienteRepository>();
        _handler = new CancelarClienteCommandHandler(_clienteRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ComClienteExistente_DeveCancelarCliente()
    {
        // Arrange
        var clienteId = 1L;
        var cliente = FixtureFactory.CriarClienteValido();
        
        _clienteRepositoryMock.Setup(x => x.ObterPorIdAsync(clienteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cliente);

        _clienteRepositoryMock.Setup(x => x.AtualizarAsync(It.IsAny<Cliente>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var command = new CancelarClienteCommand(clienteId);

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        cliente.Status.Should().Be(StatusCliente.Cancelado);
        cliente.DataCancelamento.Should().NotBeNull();
        _clienteRepositoryMock.Verify(x => x.AtualizarAsync(cliente, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ComClienteInexistente_DeveRetornarErro()
    {
        // Arrange
        var clienteId = 999L;
        
        _clienteRepositoryMock.Setup(x => x.ObterPorIdAsync(clienteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Cliente?)null);

        var command = new CancelarClienteCommand(clienteId);

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("não encontrado"));
        _clienteRepositoryMock.Verify(x => x.AtualizarAsync(It.IsAny<Cliente>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ComClienteJaCancelado_DeveRetornarErro()
    {
        // Arrange
        var clienteId = 1L;
        var cliente = FixtureFactory.CriarClienteValido();
        cliente.Cancelar(); // Já cancela o cliente
        
        _clienteRepositoryMock.Setup(x => x.ObterPorIdAsync(clienteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cliente);

        var command = new CancelarClienteCommand(clienteId);

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("já está cancelado"));
        _clienteRepositoryMock.Verify(x => x.AtualizarAsync(It.IsAny<Cliente>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
