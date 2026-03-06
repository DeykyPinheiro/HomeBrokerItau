using FluentAssertions;
using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Cestas.Domain.Enums;
using HomeBrokerItau.Modules.Cestas.Domain.Events;
using HomeBrokerItau.UnitTests.TestHelpers;
using Xunit;

namespace HomeBrokerItau.UnitTests.Modules.Cestas.Domain.Entities;

public class CestaTests
{
    [Fact]
    public void Criar_Com5AtivosValidosSoma100_DeveCriarCestaAtiva() // RN-014, RN-015
    {
        // Arrange
        var nome = "Top Five Itaú";
        var descricao = "Cesta de recomendação diversificada";
        var ativos = FixtureFactory.CriarAtivosCestaDomainValidos();

        // Act
        var resultado = Cesta.Criar(nome, descricao, ativos);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        resultado.Value.Should().NotBeNull();
        resultado.Value!.Nome.Should().Be(nome);
        resultado.Value.Descricao.Should().Be(descricao);
        resultado.Value.Status.Should().Be(StatusCesta.Ativa);
        resultado.Value.Ativos.Should().HaveCount(5);
        resultado.Value.EstaAtiva.Should().BeTrue();
    }

    [Fact]
    public void Criar_Com4Ativos_DeveRetornarErro() // RN-014
    {
        // Arrange
        var nome = "Top Five Itaú";
        var descricao = "Cesta inválida";
        var ativos = FixtureFactory.CriarAtivosCestaDomainCom4Ativos();

        // Act
        var resultado = Cesta.Criar(nome, descricao, ativos);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("5") && e.Contains("ativos"));
    }

    [Fact]
    public void Criar_Com6Ativos_DeveRetornarErro() // RN-014
    {
        // Arrange
        var nome = "Top Five Itaú";
        var descricao = "Cesta inválida";
        var ativos = FixtureFactory.CriarAtivosCestaDomainCom6Ativos();

        // Act
        var resultado = Cesta.Criar(nome, descricao, ativos);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("5") && e.Contains("ativos"));
    }

    [Fact]
    public void Criar_ComSomaPercentuais90_DeveRetornarErro() // RN-015
    {
        // Arrange
        var nome = "Top Five Itaú";
        var descricao = "Cesta inválida";
        var ativos = FixtureFactory.CriarAtivosCestaDomainComSoma90();

        // Act
        var resultado = Cesta.Criar(nome, descricao, ativos);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("100%") || e.Contains("100"));
    }

    [Fact]
    public void Criar_ComSomaPercentuais110_DeveRetornarErro() // RN-015
    {
        // Arrange
        var nome = "Top Five Itaú";
        var descricao = "Cesta inválida";
        var ativos = FixtureFactory.CriarAtivosCestaDomainComSoma110();

        // Act
        var resultado = Cesta.Criar(nome, descricao, ativos);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("100%") || e.Contains("100"));
    }

    [Fact]
    public void Criar_ComPercentualZero_DeveRetornarErro() // RN-016
    {
        // Arrange
        var nome = "Top Five Itaú";
        var descricao = "Cesta inválida";
        var ativos = FixtureFactory.CriarAtivosCestaDomainComPercentualZero();

        // Act
        var resultado = Cesta.Criar(nome, descricao, ativos);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("maior que 0") || e.Contains("> 0"));
    }

    [Fact]
    public void Criar_ComPercentualNegativo_DeveRetornarErro() // RN-016
    {
        // Arrange
        var nome = "Top Five Itaú";
        var descricao = "Cesta inválida";
        var ativos = new List<AtivoCestaInput>
        {
            new("PETR4", -10m, 1),
            new("VALE3", 30m, 2),
            new("ITUB4", 30m, 3),
            new("BBDC4", 25m, 4),
            new("WEGE3", 25m, 5)
        };

        // Act
        var resultado = Cesta.Criar(nome, descricao, ativos);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("maior que 0") || e.Contains("> 0"));
    }

    [Fact]
    public void Criar_ComTickersDuplicados_DeveRetornarErro()
    {
        // Arrange
        var nome = "Top Five Itaú";
        var descricao = "Cesta inválida";
        var ativos = FixtureFactory.CriarAtivosCestaDomainComTickersDuplicados();

        // Act
        var resultado = Cesta.Criar(nome, descricao, ativos);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("duplicados") || e.Contains("duplicado"));
    }

    [Fact]
    public void Criar_ComOrdemForaDoRange_DeveRetornarErro()
    {
        // Arrange
        var nome = "Top Five Itaú";
        var descricao = "Cesta inválida";
        var ativos = new List<AtivoCestaInput>
        {
            new("PETR4", 20m, 0), // Ordem inválida
            new("VALE3", 20m, 2),
            new("ITUB4", 20m, 3),
            new("BBDC4", 20m, 4),
            new("WEGE3", 20m, 5)
        };

        // Act
        var resultado = Cesta.Criar(nome, descricao, ativos);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("Ordem") || e.Contains("ordem"));
    }

    [Fact]
    public void Desativar_QuandoAtiva_DeveDefinirStatusDesativada()
    {
        // Arrange
        var cesta = FixtureFactory.CriarCestaValida();

        // Act
        cesta.Desativar();

        // Assert
        cesta.Status.Should().Be(StatusCesta.Desativada);
        cesta.DataDesativacao.Should().NotBeNull();
        cesta.DataDesativacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        cesta.EstaAtiva.Should().BeFalse();
    }

    [Fact]
    public void Desativar_QuandoJaDesativada_DeveLancarExcecao()
    {
        // Arrange
        var cesta = FixtureFactory.CriarCestaValida();
        cesta.Desativar();

        // Act
        Action act = () => cesta.Desativar();

        // Assert
        act.Should().Throw<Exception>()
            .WithMessage("*já está desativada*");
    }

    [Fact]
    public void EstaAtiva_QuandoStatusAtiva_DeveRetornarTrue()
    {
        // Arrange
        var cesta = FixtureFactory.CriarCestaValida();

        // Act & Assert
        cesta.EstaAtiva.Should().BeTrue();
        cesta.Status.Should().Be(StatusCesta.Ativa);
    }

    [Fact]
    public void Criar_ComPercentuaisDecimaisQueSomam100_DeveCriarCesta()
    {
        // Arrange
        var nome = "Top Five Itaú";
        var descricao = "Cesta com percentuais decimais";
        var ativos = FixtureFactory.CriarAtivosCestaDomainComPercentuaisDecimais();

        // Act
        var resultado = Cesta.Criar(nome, descricao, ativos);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        resultado.Value!.Ativos.Sum(a => a.PercentualAlocacao).Should().Be(100m);
    }

    [Fact]
    public void Criar_ComTickersMaiusculosEMinusculos_DeveNormalizarParaMaiusculos()
    {
        // Arrange
        var nome = "Top Five Itaú";
        var descricao = "Cesta com tickers mistos";
        var ativos = new List<HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCestaInput>
        {
            new("petr4", 20m, 1),
            new("Vale3", 20m, 2),
            new("itub4", 20m, 3),
            new("BBDC4", 20m, 4),
            new("wege3", 20m, 5)
        };

        // Act
        var resultado = Cesta.Criar(nome, descricao, ativos);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        resultado.Value!.Ativos.All(a => a.Ticker == a.Ticker.ToUpper()).Should().BeTrue();
    }

    [Fact]
    public void Criar_ComOrdemDiferente_DeveOrdenarAtivos()
    {
        // Arrange
        var nome = "Top Five Itaú";
        var descricao = "Cesta com ordem diferente";
        var ativos = FixtureFactory.CriarAtivosCestaDomainComOrdemDiferente();

        // Act
        var resultado = Cesta.Criar(nome, descricao, ativos);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        var ativosOrdenados = resultado.Value!.Ativos.OrderBy(a => a.Ordem).ToList();
        ativosOrdenados[0].Ordem.Should().Be(1);
        ativosOrdenados[1].Ordem.Should().Be(2);
        ativosOrdenados[2].Ordem.Should().Be(3);
        ativosOrdenados[3].Ordem.Should().Be(4);
        ativosOrdenados[4].Ordem.Should().Be(5);
    }

    [Fact]
    public void Criar_ComDescricaoNula_DeveCriarCestaComDescricaoVazia()
    {
        // Arrange
        var nome = "Top Five Itaú";
        string? descricao = null;
        var ativos = FixtureFactory.CriarAtivosCestaDomainValidos();

        // Act
        var resultado = Cesta.Criar(nome, descricao!, ativos);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        resultado.Value!.Descricao.Should().BeEmpty();
    }

    [Fact]
    public void Criar_ComNomeVazio_DeveRetornarErro()
    {
        // Arrange
        var nome = "";
        var descricao = "Cesta de recomendação";
        var ativos = FixtureFactory.CriarAtivosCestaDomainValidos();

        // Act
        var resultado = Cesta.Criar(nome, descricao, ativos);

        // Assert
        resultado.IsFailure.Should().BeTrue();
        resultado.Errors.Should().Contain(e => e.Contains("Nome"));
    }

    [Fact]
    public void Criar_DeveDefinirDataCriacao()
    {
        // Arrange
        var nome = "Top Five Itaú";
        var descricao = "Cesta de recomendação";
        var ativos = FixtureFactory.CriarAtivosCestaDomainValidos();

        // Act
        var resultado = Cesta.Criar(nome, descricao, ativos);

        // Assert
        resultado.IsSuccess.Should().BeTrue();
        resultado.Value!.DataCriacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }
}
