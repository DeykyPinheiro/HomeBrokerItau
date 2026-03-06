using HomeBrokerItau.Modules.Compras.Application.DTOs;
using HomeBrokerItau.Modules.Compras.Domain.Services;

namespace HomeBrokerItau.UnitTests.Modules.Compras.Domain.Services;

public class CalculadoraProporcaoServiceTests
{
    private readonly CalculadoraProporcaoService _service = new();

    [Fact]
    public void CalcularProporcoes_ComTresClientes_DeveRetornarProporcaoCorreta()
    {
        // Arrange
        var clientes = new List<ClienteAporteDto>
        {
            new() { ClienteId = 1, Nome = "Cliente A", ValorAporte = 1000m, Proporcao = 0 },
            new() { ClienteId = 2, Nome = "Cliente B", ValorAporte = 2000m, Proporcao = 0 },
            new() { ClienteId = 3, Nome = "Cliente C", ValorAporte = 500m, Proporcao = 0 }
        };

        // Act
        var result = _service.CalcularProporcoes(clientes.AsReadOnly());

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Equal(0.2857m, result.First(r => r.ClienteId == 1).Proporcao, 4);
        Assert.Equal(0.5714m, result.First(r => r.ClienteId == 2).Proporcao, 4);
        Assert.Equal(0.1429m, result.First(r => r.ClienteId == 3).Proporcao, 4);
    }

    [Fact]
    public void CalcularProporcoes_ListaVazia_DeveRetornarListaVazia()
    {
        // Act
        var result = _service.CalcularProporcoes(Array.Empty<ClienteAporteDto>());

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public void CalcularProporcoes_ApenasUmCliente_DeveRetornarProporcao100Porcento()
    {
        // Arrange
        var clientes = new List<ClienteAporteDto>
        {
            new() { ClienteId = 1, Nome = "Cliente A", ValorAporte = 1000m, Proporcao = 0 }
        };

        // Act
        var result = _service.CalcularProporcoes(clientes.AsReadOnly());

        // Assert
        Assert.Single(result);
        Assert.Equal(1.0m, result.First().Proporcao);
        Assert.Equal(100m, result.First().Percentual);
    }

    [Fact]
    public void CalcularProporcoes_DeveOrdenarPorProporcaoDecrescente()
    {
        // Arrange
        var clientes = new List<ClienteAporteDto>
        {
            new() { ClienteId = 1, Nome = "Cliente A", ValorAporte = 100m, Proporcao = 0 },
            new() { ClienteId = 2, Nome = "Cliente B", ValorAporte = 500m, Proporcao = 0 },
            new() { ClienteId = 3, Nome = "Cliente C", ValorAporte = 300m, Proporcao = 0 }
        };

        // Act
        var result = _service.CalcularProporcoes(clientes.AsReadOnly()).ToList();

        // Assert
        Assert.Equal(2, result[0].ClienteId); // Maior aporte primeiro
        Assert.Equal(3, result[1].ClienteId);
        Assert.Equal(1, result[2].ClienteId); // Menor aporte por último
    }

    [Fact]
    public void CalcularProporcoes_SomaDeProporcoes_DeveSer1()
    {
        // Arrange
        var clientes = new List<ClienteAporteDto>
        {
            new() { ClienteId = 1, Nome = "Cliente A", ValorAporte = 333.33m, Proporcao = 0 },
            new() { ClienteId = 2, Nome = "Cliente B", ValorAporte = 666.67m, Proporcao = 0 },
            new() { ClienteId = 3, Nome = "Cliente C", ValorAporte = 1000m, Proporcao = 0 }
        };

        // Act
        var result = _service.CalcularProporcoes(clientes.AsReadOnly());
        var somaProporcoes = result.Sum(r => r.Proporcao);

        // Assert
        Assert.Equal(1.0m, somaProporcoes);
    }

    [Fact]
    public void CalcularProporcoes_ValorNaoDivisivelPor3_DeveUsarDivisaoExata()
    {
        // Arrange - RN-025: Valor mensal / 3
        var valorMensal = 1000m;
        var valorPorData = valorMensal / 3; // 333.33...

        var clientes = new List<ClienteAporteDto>
        {
            new() { ClienteId = 1, Nome = "Cliente A", ValorAporte = valorPorData, Proporcao = 0 }
        };

        // Act
        var result = _service.CalcularProporcoes(clientes.AsReadOnly());

        // Assert
        Assert.Single(result);
        Assert.Equal(1.0m, result.First().Proporcao);
    }

    [Fact]
    public void CalcularProporcoes_TodosAportesZero_DeveRetornarListaVazia()
    {
        // Arrange
        var clientes = new List<ClienteAporteDto>
        {
            new() { ClienteId = 1, Nome = "Cliente A", ValorAporte = 0m, Proporcao = 0 },
            new() { ClienteId = 2, Nome = "Cliente B", ValorAporte = 0m, Proporcao = 0 }
        };

        // Act
        var result = _service.CalcularProporcoes(clientes.AsReadOnly());

        // Assert
        Assert.Empty(result);
    }
}
