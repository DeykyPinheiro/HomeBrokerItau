using FluentAssertions;
using HomeBrokerItau.Infrastructure.Persistence;
using HomeBrokerItau.IntegrationTests.Fixtures;
using HomeBrokerItau.IntegrationTests.Helpers;
using HomeBrokerItau.Modules.Compras.Application.DTOs;
using HomeBrokerItau.Modules.Compras.Application.Services;
using HomeBrokerItau.Modules.Compras.Domain.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HomeBrokerItau.IntegrationTests.Tests.CompraProgramada;

public class DistribuicaoProporcionalTests : IClassFixture<IntegrationTestFixture>, IAsyncLifetime
{
    private readonly IntegrationTestFixture _fixture;
    private HomeBrokerDbContext _dbContext = null!;
    private ICalculadoraProporcaoService _calculadoraProporcaoService = null!;
    private IDistribuidorProporcionalService _distribuidorProporcionalService = null!;
    private ICompraConsolidadoraService _consolidadoraService = null!;

    public DistribuicaoProporcionalTests(IntegrationTestFixture fixture)
    {
        _fixture = fixture;
    }

    public async Task InitializeAsync()
    {
        _dbContext = _fixture.GetDbContext();
        await DatabaseSeeder.LimparDadosAsync(_dbContext);

        var scope = _fixture.CreateScope();
        _calculadoraProporcaoService = scope.ServiceProvider.GetRequiredService<ICalculadoraProporcaoService>();
        _distribuidorProporcionalService = scope.ServiceProvider.GetRequiredService<IDistribuidorProporcionalService>();
        _consolidadoraService = scope.ServiceProvider.GetRequiredService<ICompraConsolidadoraService>();
    }

    public async Task DisposeAsync()
    {
        await DatabaseSeeder.LimparDadosAsync(_dbContext);
        await _dbContext.DisposeAsync();
    }

    [Fact]
    public async Task CalcularProporcoes_ComTresClientes_DeveRetornarProporcaoCorreta()
    {
        // Arrange - RN-034, RN-035: Proporcao = Aporte do Cliente / Total de Aportes
        var (clienteAId, clienteBId, clienteCId) = await DatabaseSeeder.SeedClientesAtivosAsync(_dbContext);

        var dataReferencia = new DateTime(2026, 3, 5);
        var agrupamento = await _consolidadoraService.AgruparClientesAsync(dataReferencia, CancellationToken.None);

        // Act
        var proporcoes = _calculadoraProporcaoService.CalcularProporcoes(agrupamento.Clientes);

        // Assert
        proporcoes.Should().HaveCount(3);

        // Cliente A: 1000/2000 = 50%
        var propA = proporcoes.First(p => p.ClienteId == clienteAId);
        propA.Percentual.Should().Be(50m);

        // Cliente B: 500/2000 = 25%
        var propB = proporcoes.First(p => p.ClienteId == clienteBId);
        propB.Percentual.Should().Be(25m);

        // Cliente C: 500/2000 = 25%
        var propC = proporcoes.First(p => p.ClienteId == clienteCId);
        propC.Percentual.Should().Be(25m);

        proporcoes.Sum(p => p.Percentual).Should().Be(100m);
    }

    [Fact]
    public async Task CalcularDistribuicao_Proporcional_DeveTruncarCorretamente()
    {
        // Arrange - RN-036: Quantidade por cliente = TRUNCAR(Proporcao x Quantidade Total)
        var (clienteAId, clienteBId, clienteCId) = await DatabaseSeeder.SeedClientesAtivosAsync(_dbContext);
        var cestaId = await DatabaseSeeder.SeedCestaAtivaAsync(_dbContext);
        await DatabaseSeeder.SeedCotacoesAsync(_dbContext, new DateTime(2026, 3, 5));

        var dataReferencia = new DateTime(2026, 3, 5);
        var agrupamento = await _consolidadoraService.AgruparClientesAsync(dataReferencia, CancellationToken.None);
        var proporcoes = _calculadoraProporcaoService.CalcularProporcoes(agrupamento.Clientes);

        // Simular quantidades calculadas
        var quantidades = new List<QuantidadeAtivoDto>
        {
            // Total de 30 PETR4 disponíveis
            new() { Ticker = "PETR4", QuantidadeCalculada = 28, SaldoMasterDisponivel = 2, QuantidadeFinalComprar = 28, Cotacao = 35.00m }
        };

        // Act
        var distribuicoes = _distribuidorProporcionalService.CalcularDistribuicao(proporcoes, quantidades);

        // Assert
        // Total disponível: 28 + 2 = 30
        // Cliente A (50%): TRUNCAR(30 x 0,50) = 15
        // Cliente B (25%): TRUNCAR(30 x 0,25) = 7
        // Cliente C (25%): TRUNCAR(30 x 0,25) = 7
        // Total distribuído: 15 + 7 + 7 = 29
        // Resíduo: 30 - 29 = 1

        var distPetr4 = distribuicoes.Where(d => d.Ticker == "PETR4").ToList();
        distPetr4.Should().HaveCount(3);

        var distA = distPetr4.First(d => d.ClienteId == clienteAId);
        distA.QuantidadeDistribuida.Should().Be(15);

        var distB = distPetr4.First(d => d.ClienteId == clienteBId);
        distB.QuantidadeDistribuida.Should().Be(7);

        var distC = distPetr4.First(d => d.ClienteId == clienteCId);
        distC.QuantidadeDistribuida.Should().Be(7);

        distPetr4.Sum(d => d.QuantidadeDistribuida).Should().Be(29);
        distPetr4.First().Residuo.Should().Be(1);
    }

    [Fact]
    public async Task CalcularDistribuicao_UmCliente_DeveReceberTudo()
    {
        // Arrange - Apenas 1 cliente
        var clienteResult = HomeBrokerItau.Modules.Clientes.Domain.Entities.Cliente.Criar(
            "99999999999", "Cliente Unico", "unico@teste.com", 3000m);

        clienteResult.IsSuccess.Should().BeTrue();
        _dbContext.Clientes.Add(clienteResult.Value!);
        await _dbContext.SaveChangesAsync();

        var custodiaMaster = new HomeBrokerItau.Modules.Custodia.Domain.Entities.CustodiaMaster(
            clienteResult.Value!.Id, 0);
        _dbContext.CustodiasMaster.Add(custodiaMaster);
        await _dbContext.SaveChangesAsync();

        var dataReferencia = new DateTime(2026, 3, 5);
        var agrupamento = await _consolidadoraService.AgruparClientesAsync(dataReferencia, CancellationToken.None);
        var proporcoes = _calculadoraProporcaoService.CalcularProporcoes(agrupamento.Clientes);

        var quantidades = new List<QuantidadeAtivoDto>
        {
            new() { Ticker = "PETR4", QuantidadeCalculada = 100, SaldoMasterDisponivel = 0, QuantidadeFinalComprar = 100, Cotacao = 35.00m }
        };

        // Act
        var distribuicoes = _distribuidorProporcionalService.CalcularDistribuicao(proporcoes, quantidades);

        // Assert
        distribuicoes.Should().HaveCount(1);
        distribuicoes.First().QuantidadeDistribuida.Should().Be(100);
        distribuicoes.First().ProporcaoAplicada.Should().Be(100m);
    }

    [Fact]
    public async Task CalcularDistribuicao_QuantidadeTotal_DeveIncluirSaldoMaster()
    {
        // Arrange - RN-037: Quantidade total = compradas + saldo master
        var (clienteAId, clienteBId, clienteCId) = await DatabaseSeeder.SeedClientesAtivosAsync(_dbContext);

        var dataReferencia = new DateTime(2026, 3, 5);
        var agrupamento = await _consolidadoraService.AgruparClientesAsync(dataReferencia, CancellationToken.None);
        var proporcoes = _calculadoraProporcaoService.CalcularProporcoes(agrupamento.Clientes);

        // 28 compradas + 2 saldo master = 30 disponíveis
        var quantidades = new List<QuantidadeAtivoDto>
        {
            new()
            {
                Ticker = "PETR4",
                QuantidadeCalculada = 28,
                SaldoMasterDisponivel = 2,
                QuantidadeFinalComprar = 28,
                Cotacao = 35.00m
            }
        };

        // Act
        var distribuicoes = _distribuidorProporcionalService.CalcularDistribuicao(proporcoes, quantidades);

        // Assert
        var distPetr4 = distribuicoes.Where(d => d.Ticker == "PETR4").ToList();

        // Total distribuído deve ser baseado em 30 (28 + 2)
        // Cliente A (50%): TRUNCAR(30 x 0,50) = 15
        // Cliente B (25%): TRUNCAR(30 x 0,25) = 7
        // Cliente C (25%): TRUNCAR(30 x 0,25) = 7
        // Total: 29, Resíduo: 1

        distPetr4.Sum(d => d.QuantidadeDistribuida).Should().Be(29);
        distPetr4.First().Residuo.Should().Be(1);
    }
}
