using FluentAssertions;
using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using HomeBrokerItau.Modules.Clientes.Domain.Enums;
using HomeBrokerItau.Modules.Clientes.Domain.Events;
using HomeBrokerItau.UnitTests.TestHelpers;
using Xunit;

namespace HomeBrokerItau.UnitTests.Modules.Clientes.Domain.Entities;

public class ClienteTests
{
    [Fact]
    public void CriarCliente_ComDadosValidos_DeveCriarClienteAtivo()
    {
        // Arrange
        var cpf = FixtureFactory.GerarCpfValido();
        var nome = "João Silva";
        var email = "joao.silva@email.com";
        var valorAporte = 500m;

        // Act
        var resultado = Cliente.Criar(cpf, nome, email, valorAporte);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        resultado.Value.Should().NotBeNull();
        resultado.Value!.Nome.Should().Be(nome);
        resultado.Value.Cpf.Valor.Should().Be(cpf);
        resultado.Value.Email.Endereco.Should().Be(email.ToLowerInvariant());
        resultado.Value.ValorAporteMensal.Should().Be(valorAporte);
        resultado.Value.Status.Should().Be(StatusCliente.Ativo);
        resultado.Value.DataAdesao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void CriarCliente_ComCpfInvalido_DeveRetornarErro()
    {
        // Arrange
        var cpfInvalido = "12345678900";
        var nome = "João Silva";
        var email = "joao.silva@email.com";
        var valorAporte = 500m;

        // Act
        var resultado = Cliente.Criar(cpfInvalido, nome, email, valorAporte);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("CPF inválido"));
    }

    [Fact]
    public void CriarCliente_ComEmailInvalido_DeveRetornarErro()
    {
        // Arrange
        var cpf = FixtureFactory.GerarCpfValido();
        var nome = "João Silva";
        var emailInvalido = "email-invalido";
        var valorAporte = 500m;

        // Act
        var resultado = Cliente.Criar(cpf, nome, emailInvalido, valorAporte);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("email") || e.Contains("Email"));
    }

    [Fact]
    public void CriarCliente_ComValorAporteMenorQueMinimo_DeveRetornarErro()
    {
        // Arrange
        var cpf = FixtureFactory.GerarCpfValido();
        var nome = "João Silva";
        var email = "joao.silva@email.com";
        var valorAporte = 50m; // Menor que R$ 100

        // Act
        var resultado = Cliente.Criar(cpf, nome, email, valorAporte);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("mínimo") || e.Contains("100"));
    }

    [Fact]
    public void CriarCliente_ComNomeVazio_DeveRetornarErro()
    {
        // Arrange
        var cpf = FixtureFactory.GerarCpfValido();
        var nome = "";
        var email = "joao.silva@email.com";
        var valorAporte = 500m;

        // Act
        var resultado = Cliente.Criar(cpf, nome, email, valorAporte);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("Nome"));
    }

    [Fact]
    public void CancelarCliente_QuandoAtivo_DeveDefinirAtivoComoFalse()
    {
        // Arrange
        var cliente = FixtureFactory.CriarClienteValido();

        // Act
        cliente.Cancelar();

        // Assert
        cliente.Status.Should().Be(StatusCliente.Cancelado);
        cliente.DataCancelamento.Should().NotBeNull();
        cliente.DataCancelamento.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void CancelarCliente_QuandoJaCancelado_DeveLancarExcecao()
    {
        // Arrange
        var cliente = FixtureFactory.CriarClienteValido();
        cliente.Cancelar();

        // Act
        Action act = () => cliente.Cancelar();

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*já está cancelado*");
    }

    [Fact]
    public void AlterarValorAporte_ComValorValido_DeveAtualizarValor()
    {
        // Arrange
        var cliente = FixtureFactory.CriarClienteValido();
        var valorAnterior = cliente.ValorAporteMensal;
        var novoValor = 1000m;

        // Act
        cliente.AlterarValorAporte(novoValor);

        // Assert
        cliente.ValorAporteMensal.Should().Be(novoValor);
    }

    [Fact]
    public void AlterarValorAporte_ComValorInvalido_DeveLancarExcecao()
    {
        // Arrange
        var cliente = FixtureFactory.CriarClienteValido();
        var novoValor = 50m; // Menor que R$ 100

        // Act
        Action act = () => cliente.AlterarValorAporte(novoValor);

        // Assert
        act.Should().Throw<Exception>()
            .WithMessage("*mínimo*");
    }

    [Fact]
    public void CriarCliente_ComCpfFormatado_DeveRemoverFormatacao()
    {
        // Arrange
        var cpfFormatado = FixtureFactory.GerarCpfFormatado();
        var nome = "João Silva";
        var email = "joao.silva@email.com";
        var valorAporte = 500m;

        // Act
        var resultado = Cliente.Criar(cpfFormatado, nome, email, valorAporte);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        resultado.Value!.Cpf.Valor.Should().Be("52998224725");
        resultado.Value.Cpf.Valor.Should().NotContain(".");
        resultado.Value.Cpf.Valor.Should().NotContain("-");
    }

    [Fact]
    public void CriarCliente_ComEmailMaiusculas_DeveNormalizarParaMinusculas()
    {
        // Arrange
        var cpf = FixtureFactory.GerarCpfValido();
        var nome = "João Silva";
        var email = "JOAO.SILVA@EMAIL.COM";
        var valorAporte = 500m;

        // Act
        var resultado = Cliente.Criar(cpf, nome, email, valorAporte);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        resultado.Value!.Email.Endereco.Should().Be("joao.silva@email.com");
    }

    [Fact]
    public void CriarCliente_ComValorAporteExatamenteNoMinimo_DeveCriarCliente()
    {
        // Arrange
        var cpf = FixtureFactory.GerarCpfValido();
        var nome = "João Silva";
        var email = "joao.silva@email.com";
        var valorAporte = 100m; // Exatamente o mínimo

        // Act
        var resultado = Cliente.Criar(cpf, nome, email, valorAporte);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        resultado.Value!.ValorAporteMensal.Should().Be(100m);
    }

    [Fact]
    public void CriarCliente_DevePublicarEventoClienteAdesaoRealizada()
    {
        // Arrange
        var cpf = FixtureFactory.GerarCpfValido();
        var nome = "João Silva";
        var email = "joao.silva@email.com";
        var valorAporte = 500m;

        // Act
        var resultado = Cliente.Criar(cpf, nome, email, valorAporte);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        resultado.Value!.DomainEvents.Should().ContainSingle();
        resultado.Value.DomainEvents.First().Should().BeOfType<ClienteAdesaoRealizadaEvent>();
    }

    [Fact]
    public void AlterarValorAporte_DevePublicarEventoValorAporteAlterado()
    {
        // Arrange
        var cliente = FixtureFactory.CriarClienteValido();
        cliente.ClearDomainEvents();
        var novoValor = 1000m;

        // Act
        cliente.AlterarValorAporte(novoValor);

        // Assert
        cliente.DomainEvents.Should().ContainSingle();
        cliente.DomainEvents.First().Should().BeOfType<ValorAporteAlteradoEvent>();
    }

    [Fact]
    public void CancelarCliente_DevePublicarEventoClienteCancelado()
    {
        // Arrange
        var cliente = FixtureFactory.CriarClienteValido();
        cliente.ClearDomainEvents();

        // Act
        cliente.Cancelar();

        // Assert
        cliente.DomainEvents.Should().ContainSingle();
        cliente.DomainEvents.First().Should().BeOfType<ClienteCanceladoEvent>();
    }
}
