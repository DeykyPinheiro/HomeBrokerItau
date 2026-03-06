using FluentAssertions;
using HomeBrokerItau.Modules.Clientes.Application.Commands.Adesao;
using HomeBrokerItau.Modules.Clientes.Application.DTOs;
using HomeBrokerItau.Modules.Clientes.Application.Interfaces;
using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using HomeBrokerItau.Modules.Clientes.Domain.Events;
using Moq;
using Xunit;

namespace HomeBrokerItau.UnitTests.Modules.Clientes.Application.Commands;

public class RealizarAdesaoCommandHandlerTests
{
    private readonly Mock<IClienteRepository> _clienteRepositoryMock;
    private readonly Mock<IContaGraficaRepository> _contaGraficaRepositoryMock;
    private readonly Mock<ICustodiaFilhoteRepository> _custodiaFilhoteRepositoryMock;
    private readonly RealizarAdesaoCommandHandler _handler;

    public RealizarAdesaoCommandHandlerTests()
    {
        _clienteRepositoryMock = new Mock<IClienteRepository>();
        _contaGraficaRepositoryMock = new Mock<IContaGraficaRepository>();
        _custodiaFilhoteRepositoryMock = new Mock<ICustodiaFilhoteRepository>();
        _handler = new RealizarAdesaoCommandHandler(
            _clienteRepositoryMock.Object,
            _contaGraficaRepositoryMock.Object,
            _custodiaFilhoteRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ComDadosValidos_DeveCriarClienteContaECustodia()
    {
        // Arrange
        var command = new RealizarAdesaoCommand(
            "52998224725",
            "João Silva",
            "joao.silva@email.com",
            500m);

        _clienteRepositoryMock.Setup(x => x.ExisteCpfAsync("52998224725", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        Cliente? clienteSalvo = null;
        _clienteRepositoryMock.Setup(x => x.AdicionarAsync(It.IsAny<Cliente>(), It.IsAny<CancellationToken>()))
            .Callback<Cliente, CancellationToken>((c, _) => clienteSalvo = c)
            .Returns(Task.CompletedTask);

        _contaGraficaRepositoryMock.Setup(x => x.AdicionarAsync(It.IsAny<ContaGrafica>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _custodiaFilhoteRepositoryMock.Setup(x => x.AdicionarAsync(It.IsAny<CustodiaFilhote>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        resultado.Value.Should().NotBeNull();
        resultado.Value!.Nome.Should().Be("João Silva");
        resultado.Value.Cpf.Should().Be("52998224725");
        resultado.Value.Email.Should().Be("joao.silva@email.com");
        resultado.Value.ValorAporteMensal.Should().Be(500m);

        _clienteRepositoryMock.Verify(x => x.AdicionarAsync(It.IsAny<Cliente>(), It.IsAny<CancellationToken>()), Times.Once);
        _contaGraficaRepositoryMock.Verify(x => x.AdicionarAsync(It.IsAny<ContaGrafica>(), It.IsAny<CancellationToken>()), Times.Once);
        _custodiaFilhoteRepositoryMock.Verify(x => x.AdicionarAsync(It.IsAny<CustodiaFilhote>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ComCpfDuplicado_DeveRetornarErro() // RN-002
    {
        // Arrange
        var command = new RealizarAdesaoCommand(
            "52998224725",
            "João Silva",
            "joao.silva@email.com",
            500m);

        _clienteRepositoryMock.Setup(x => x.ExisteCpfAsync("52998224725", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("CPF") && e.Contains("cadastrado"));

        _clienteRepositoryMock.Verify(x => x.AdicionarAsync(It.IsAny<Cliente>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ComValorMenorQueMinimo_DeveRetornarErro() // RN-003
    {
        // Arrange
        var command = new RealizarAdesaoCommand(
            "52998224725",
            "João Silva",
            "joao.silva@email.com",
            50m); // Menor que R$ 100

        _clienteRepositoryMock.Setup(x => x.ExisteCpfAsync("52998224725", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("mínimo") || e.Contains("100"));
    }

    [Fact]
    public async Task Handle_ComEmailInvalido_DeveRetornarErro()
    {
        // Arrange
        var command = new RealizarAdesaoCommand(
            "52998224725",
            "João Silva",
            "email-invalido",
            500m);

        _clienteRepositoryMock.Setup(x => x.ExisteCpfAsync("52998224725", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("email") || e.Contains("Email"));
    }

    [Fact]
    public async Task Handle_DevePublicarEventoClienteAdesaoRealizada()
    {
        // Arrange
        var command = new RealizarAdesaoCommand(
            "52998224725",
            "João Silva",
            "joao.silva@email.com",
            500m);

        _clienteRepositoryMock.Setup(x => x.ExisteCpfAsync("52998224725", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _clienteRepositoryMock.Setup(x => x.AdicionarAsync(It.IsAny<Cliente>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _contaGraficaRepositoryMock.Setup(x => x.AdicionarAsync(It.IsAny<ContaGrafica>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _custodiaFilhoteRepositoryMock.Setup(x => x.AdicionarAsync(It.IsAny<CustodiaFilhote>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        // O evento é adicionado ao cliente durante a criação
        // Verificamos se o cliente foi salvo (o que implica que o evento foi publicado)
        _clienteRepositoryMock.Verify(x => x.AdicionarAsync(
            It.Is<Cliente>(c => c.DomainEvents.Any(e => e is ClienteAdesaoRealizadaEvent)),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ComCpfFormatado_DeveNormalizarAntesDeVerificarDuplicidade()
    {
        // Arrange
        var command = new RealizarAdesaoCommand(
            "529.982.247-25", // Formatado
            "João Silva",
            "joao.silva@email.com",
            500m);

        _clienteRepositoryMock.Setup(x => x.ExisteCpfAsync("52998224725", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _clienteRepositoryMock.Setup(x => x.AdicionarAsync(It.IsAny<Cliente>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _contaGraficaRepositoryMock.Setup(x => x.AdicionarAsync(It.IsAny<ContaGrafica>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _custodiaFilhoteRepositoryMock.Setup(x => x.AdicionarAsync(It.IsAny<CustodiaFilhote>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var resultado = await _handler.Handle(command, CancellationToken.None);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        _clienteRepositoryMock.Verify(x => x.ExisteCpfAsync("52998224725", It.IsAny<CancellationToken>()), Times.Once);
    }
}
