using FluentAssertions;
using FluentValidation.TestHelper;
using HomeBrokerItau.Modules.Cestas.Application.Commands.AlterarCesta;
using HomeBrokerItau.Modules.Cestas.Application.Validators;
using Xunit;

namespace HomeBrokerItau.UnitTests.Modules.Cestas.Application.Validators;

public class AlterarCestaCommandValidatorTests
{
    private readonly AlterarCestaCommandValidator _validator;

    public AlterarCestaCommandValidatorTests()
    {
        _validator = new AlterarCestaCommandValidator();
    }

    [Fact]
    public void Validate_ComDadosValidos_DeveRetornarSucesso()
    {
        // Arrange
        var command = new AlterarCestaCommand(
            "Nova Top Five",
            "Nova descrição",
            new List<AtivoCestaInput>
            {
                new("PETR4", 20m, 1),
                new("VALE3", 20m, 2),
                new("ITUB4", 20m, 3),
                new("BBDC4", 20m, 4),
                new("WEGE3", 20m, 5)
            }
        );

        // Act
        var resultado = _validator.TestValidate(command);

        // Assert
        resultado.IsValid.Should().BeTrue();
        resultado.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_Com6Ativos_DeveTerErro() // RN-014
    {
        // Arrange
        var command = new AlterarCestaCommand(
            "Nova Top Five",
            "Descrição",
            new List<AtivoCestaInput>
            {
                new("PETR4", 20m, 1),
                new("VALE3", 20m, 2),
                new("ITUB4", 20m, 3),
                new("BBDC4", 20m, 4),
                new("WEGE3", 10m, 5),
                new("ABEV3", 10m, 6)
            }
        );

        // Act
        var resultado = _validator.TestValidate(command);

        // Assert
        resultado.IsValid.Should().BeFalse();
        resultado.Errors.Should().Contain(e => e.ErrorMessage.Contains("5") && e.ErrorMessage.Contains("ativos"));
    }

    [Fact]
    public void Validate_ComSoma110_DeveTerErro() // RN-015
    {
        // Arrange
        var command = new AlterarCestaCommand(
            "Nova Top Five",
            "Descrição",
            new List<AtivoCestaInput>
            {
                new("PETR4", 25m, 1),
                new("VALE3", 25m, 2),
                new("ITUB4", 20m, 3),
                new("BBDC4", 20m, 4),
                new("WEGE3", 20m, 5)
            }
        );

        // Act
        var resultado = _validator.TestValidate(command);

        // Assert
        resultado.IsValid.Should().BeFalse();
        resultado.Errors.Should().Contain(e => e.ErrorMessage.Contains("100%") || e.ErrorMessage.Contains("100"));
    }

    [Fact]
    public void Validate_ComNomeVazio_DeveTerErro()
    {
        // Arrange
        var command = new AlterarCestaCommand(
            "",
            "Descrição",
            new List<AtivoCestaInput>
            {
                new("PETR4", 20m, 1),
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
        resultado.ShouldHaveValidationErrorFor(x => x.Nome);
    }

    [Fact]
    public void Validate_ComPercentualZero_DeveTerErro() // RN-016
    {
        // Arrange
        var command = new AlterarCestaCommand(
            "Nova Top Five",
            "Descrição",
            new List<AtivoCestaInput>
            {
                new("PETR4", 0m, 1),
                new("VALE3", 25m, 2),
                new("ITUB4", 25m, 3),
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
    public void Validate_ComTickersDuplicados_DeveTerErro()
    {
        // Arrange
        var command = new AlterarCestaCommand(
            "Nova Top Five",
            "Descrição",
            new List<AtivoCestaInput>
            {
                new("PETR4", 20m, 1),
                new("PETR4", 20m, 2),
                new("ITUB4", 20m, 3),
                new("BBDC4", 20m, 4),
                new("WEGE3", 20m, 5)
            }
        );

        // Act
        var resultado = _validator.TestValidate(command);

        // Assert
        resultado.IsValid.Should().BeFalse();
        resultado.Errors.Should().Contain(e => e.ErrorMessage.Contains("duplicados") || e.ErrorMessage.Contains("duplicado"));
    }

    [Fact]
    public void Validate_ComDescricaoMaiorQue500Caracteres_DeveTerErro()
    {
        // Arrange
        var command = new AlterarCestaCommand(
            "Nova Top Five",
            new string('A', 501),
            new List<AtivoCestaInput>
            {
                new("PETR4", 20m, 1),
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
        resultado.ShouldHaveValidationErrorFor(x => x.Descricao);
    }

    [Fact]
    public void Validate_ComPercentuaisDecimaisValidos_DeveRetornarSucesso()
    {
        // Arrange
        var command = new AlterarCestaCommand(
            "Nova Top Five",
            "Descrição",
            new List<AtivoCestaInput>
            {
                new("PETR4", 20.5m, 1),
                new("VALE3", 19.5m, 2),
                new("ITUB4", 20m, 3),
                new("BBDC4", 20m, 4),
                new("WEGE3", 20m, 5)
            }
        );

        // Act
        var resultado = _validator.TestValidate(command);

        // Assert
        resultado.IsValid.Should().BeTrue();
    }
}