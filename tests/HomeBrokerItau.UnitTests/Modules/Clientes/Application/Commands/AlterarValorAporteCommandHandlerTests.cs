using FluentAssertions;
using HomeBrokerItau.Modules.Clientes.Application.Commands.AlteracaoValor;
using HomeBrokerItau.Modules.Clientes.Application.Interfaces;
using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using HomeBrokerItau.UnitTests.TestHelpers;
using Moq;
using Xunit;

namespace HomeBrokerItau.UnitTests.Modules.Clientes.Application.Commands;

public class AlterarValorAporteCommandHandlerTests
{
    private readonly Mock<IClienteRepository> _clienteRepositoryMock;
    private readonly Mock<IHistoricoAporteRepository> _historicoAporteRepositoryMock;
    private readonly AlterarValorAporteCommandHandler _handler;

    public AlterarValorAporteCommandHandlerTests()
    {
        _clienteRepositoryMock = new Mock<IClienteRepository>();
        _historicoAporteRepositoryMock = new Mock<IHistoricoAporteRepository>();
        _handler = new AlterarValorAporteCommandHandler(
            _clienteRepositoryMock.Object,
            _historicoAporteRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ComClienteExistente_DeveAlterarValor()
    {
        // Arrange
        var clienteId = 1L;
        var cliente = FixtureFactory.CriarClienteValido();
        var valorAnterior = cliente.ValorAporteMensal;
        var novoValor = 1000m;

        _clienteRepositoryMock.Setup(x => x.ObterPorIdAsync(clienteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cliente);

        _clienteRepositoryMock.Setup(x => x.AtualizarAsync(It.IsAny<Cliente>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _historicoAporteRepositoryMock.Setup(x => x.AdicionarAsync(It.IsAny<HistoricoAporte>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var command = new AlterarValorAporteCommand(clienteId, novoValor);

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        cliente.ValorAporteMensal.Should().Be(novoValor);
        _clienteRepositoryMock.Verify(x => x.AtualizarAsync(cliente, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ComClienteInexistente_DeveRetornarErro()
    {
        // Arrange
        var clienteId = 999L;

        _clienteRepositoryMock.Setup(x => x.ObterPorIdAsync(clienteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Cliente?)null);

        var command = new AlterarValorAporteCommand(clienteId, 1000m);

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("não encontrado"));
        _clienteRepositoryMock.Verify(x => x.AtualizarAsync(It.IsAny<Cliente>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ComValorInvalido_DeveRetornarErro()
    {
        // Arrange
        var clienteId = 1L;
        var cliente = FixtureFactory.CriarClienteValido();

        _clienteRepositoryMock.Setup(x => x.ObterPorIdAsync(clienteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cliente);

        var command = new AlterarValorAporteCommand(clienteId, 50m); // Menor que R$ 100

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("mínimo") || e.Contains("100"));
        _clienteRepositoryMock.Verify(x => x.AtualizarAsync(It.IsAny<Cliente>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_DeveCriarHistoricoAporte()
    {
        // Arrange
        var clienteId = 1L;
        var cliente = FixtureFactory.CriarClienteValido();
        // Definir o ID do cliente para corresponder ao esperado no teste
        typeof(Cliente).GetProperty("Id")?.SetValue(cliente, clienteId);

        var valorAnterior = cliente.ValorAporteMensal;
        var novoValor = 1000m;

        _clienteRepositoryMock.Setup(x => x.ObterPorIdAsync(clienteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cliente);

        _clienteRepositoryMock.Setup(x => x.AtualizarAsync(It.IsAny<Cliente>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        HistoricoAporte? historicoSalvo = null;
        _historicoAporteRepositoryMock.Setup(x => x.AdicionarAsync(It.IsAny<HistoricoAporte>(), It.IsAny<CancellationToken>()))
            .Callback<HistoricoAporte, CancellationToken>((h, _) => historicoSalvo = h)
            .Returns(Task.CompletedTask);

        var command = new AlterarValorAporteCommand(clienteId, novoValor);

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        _historicoAporteRepositoryMock.Verify(x => x.AdicionarAsync(
            It.Is<HistoricoAporte>(h =>
                h.ClienteId == clienteId &&
                h.ValorAnterior == valorAnterior &&
                h.ValorNovo == novoValor),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}