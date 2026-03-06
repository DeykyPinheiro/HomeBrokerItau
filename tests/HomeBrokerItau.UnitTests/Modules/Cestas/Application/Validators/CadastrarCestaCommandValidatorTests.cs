using FluentAssertions;
using FluentValidation.TestHelper;
using HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta;
using HomeBrokerItau.Modules.Cestas.Application.Validators;
using HomeBrokerItau.UnitTests.TestHelpers;
using Xunit;

namespace HomeBrokerItau.UnitTests.Modules.Cestas.Application.Validators;

public class CadastrarCestaCommandValidatorTests
{
    private readonly CadastrarCestaCommandValidator _validator;

    public CadastrarCestaCommandValidatorTests()
    {
        _validator = new CadastrarCestaCommandValidator();
    }

    [Fact]
    public void Validate_ComDadosValidos_DeveRetornarSucesso()
    {
        // Arrange
        var command = FixtureFactory.CriarCadastrarCestaCommandValido();

        // Act
        var resultado = _validator.TestValidate(command);

        // Assert
        resultado.IsValid.Should().BeTrue();
        resultado.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_ComNomeVazio_DeveTerErro()
    {
        // Arrange
        var command = new CadastrarCestaCommand(
            "",
            "Descrição",
            FixtureFactory.CriarAtivosCestaValidos()
        );

        // Act
        var resultado = _validator.TestValidate(command);

        // Assert
        resultado.IsValid.Should().BeFalse();
        resultado.ShouldHaveValidationErrorFor(x => x.Nome);
    }

    [Fact]
    public void Validate_Com4Ativos_DeveTerErro() // RN-014
    {
        // Arrange
        var command = new CadastrarCestaCommand(
            "Top Five",
            "Descrição",
            FixtureFactory.CriarAtivosCestaCom4Ativos()
        );

        // Act
        var resultado = _validator.TestValidate(command);

        // Assert
        resultado.IsValid.Should().BeFalse();
        resultado.Errors.Should().Contain(e => e.ErrorMessage.Contains("5") && e.ErrorMessage.Contains("ativos"));
    }

    [Fact]
    public void Validate_ComSoma90_DeveTerErro() // RN-015
    {
        // Arrange
        var command = new CadastrarCestaCommand(
            "Top Five",
            "Descrição",
            FixtureFactory.CriarAtivosCestaComSoma90()
        );

        // Act
        var resultado = _validator.TestValidate(command);

        // Assert
        resultado.IsValid.Should().BeFalse();
        resultado.Errors.Should().Contain(e => e.ErrorMessage.Contains("100%") || e.ErrorMessage.Contains("100"));
    }

    [Fact]
    public void Validate_ComPercentualZero_DeveTerErro() // RN-016
    {
        // Arrange
        var command = new CadastrarCestaCommand(
            "Top Five",
            "Descrição",
            FixtureFactory.CriarAtivosCestaComPercentualZero()
        );

        // Act
        var resultado = _validator.TestValidate(command);

        // Assert
        resultado.IsValid.Should().BeFalse();
        resultado.Errors.Should().Contain(e => e.ErrorMessage.Contains("maior que 0") || e.ErrorMessage.Contains("> 0"));
    }

    [Fact]
    public void Validate_ComTickersDuplicados_DeveTerErro()
    {
        // Arrange
        var command = new CadastrarCestaCommand(
            "Top Five",
            "Descrição",
            FixtureFactory.CriarAtivosCestaComTickersDuplicados()
        );

        // Act
        var resultado = _validator.TestValidate(command);

        // Assert
        resultado.IsValid.Should().BeFalse();
        resultado.Errors.Should().Contain(e => e.ErrorMessage.Contains("duplicados") || e.ErrorMessage.Contains("duplicado"));
    }

    [Fact]
    public void Validate_ComNomeMaiorQue100Caracteres_DeveTerErro()
    {
        // Arrange
        var command = new CadastrarCestaCommand(
            new string('A', 101),
            "Descrição",
            FixtureFactory.CriarAtivosCestaValidos()
        );

        // Act
        var resultado = _validator.TestValidate(command);

        // Assert
        resultado.IsValid.Should().BeFalse();
        resultado.ShouldHaveValidationErrorFor(x => x.Nome);
    }

    [Fact]
    public void Validate_ComDescricaoMaiorQue500Caracteres_DeveTerErro()
    {
        // Arrange
        var command = new CadastrarCestaCommand(
            "Top Five",
            new string('A', 501),
            FixtureFactory.CriarAtivosCestaValidos()
        );

        // Act
        var resultado = _validator.TestValidate(command);

        // Assert
        resultado.IsValid.Should().BeFalse();
        resultado.ShouldHaveValidationErrorFor(x => x.Descricao);
    }

    [Fact]
    public void Validate_ComTickerVazio_DeveTerErro()
    {
        // Arrange
        var command = new CadastrarCestaCommand(
            "Top Five",
            "Descrição",
            new List<AtivoCestaInput>
            {
                new("", 20m, 1),
                new("VALE3", 20m, 2),
                new("ITUB4", 20m, 3),
                new("BBDC4", 20m, 4),
                new("WEGE3", 20m, 5)
            }
        );

        // Act
        var resultado = _validator.TestValidate(command);

        // Assert
        resultado.IsValid.Should().BeFalse();
        resultado.Errors.Should().Contain(e => e.PropertyName.Contains("Ticker"));
    }

    [Fact]
    public void Validate_ComOrdemForaDoRange_DeveTerErro()
    {
        // Arrange
        var command = new CadastrarCestaCommand(
            "Top Five",
            "Descrição",
            new List<AtivoCestaInput>
            {
                new("PETR4", 20m, 0),
                new("VALE3", 20m, 2),
                new("ITUB4", 20m, 3),
                new("BBDC4", 20m, 4),
                new("WEGE3", 20m, 5)
            }
        );

        // Act
        var resultado = _validator.TestValidate(command);

        // Assert
        resultado.IsValid.Should().BeFalse();
        resultado.Errors.Should().Contain(e => e.PropertyName.Contains("Ordem"));
    }

    [Fact]
    public void Validate_ComPercentualNegativo_DeveTerErro()
    {
        // Arrange
        var command = new CadastrarCestaCommand(
            "Top Five",
            "Descrição",
            new List<AtivoCestaInput>
            {
                new("PETR4", -10m, 1),
                new("VALE3", 30m, 2),
                new("ITUB4", 30m, 3),
                new("BBDC4", 25m, 4),
                new("WEGE3", 25m, 5)
            }
        );

        // Act
        var resultado = _validator.TestValidate(command);

        // Assert
        resultado.IsValid.Should().BeFalse();
        resultado.Errors.Should().Contain(e => e.ErrorMessage.Contains("maior que 0") || e.ErrorMessage.Contains("> 0"));
    }

    [Fact]
    public void Validate_ComPercentualMaiorQue100_DeveTerErro()
    {
        // Arrange
        var command = new CadastrarCestaCommand(
            "Top Five",
            "Descrição",
            new List<AtivoCestaInput>
            {
                new("PETR4", 101m, 1),
                new("VALE3", 0m, 2),
                new("ITUB4", 0m, 3),
                new("BBDC4", 0m, 4),
                new("WEGE3", 0m, 5)
            }
        );

        // Act
        var resultado = _validator.TestValidate(command);

        // Assert
        resultado.IsValid.Should().BeFalse();
        resultado.Errors.Should().Contain(e => e.ErrorMessage.Contains("100"));
    }
}