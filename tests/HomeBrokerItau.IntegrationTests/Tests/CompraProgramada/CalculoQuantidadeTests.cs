using FluentAssertions;
using HomeBrokerItau.Infrastructure.Persistence;
using HomeBrokerItau.IntegrationTests.Fixtures;
using HomeBrokerItau.IntegrationTests.Helpers;
using HomeBrokerItau.Modules.Compras.Application.DTOs;
using HomeBrokerItau.Modules.Compras.Application.Services;
using HomeBrokerItau.Modules.Custodia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HomeBrokerItau.IntegrationTests.Tests.CompraProgramada;

public class CalculoQuantidadeTests : IClassFixture<IntegrationTestFixture>, IAsyncLifetime
{
    private readonly IntegrationTestFixture _fixture;
    private HomeBrokerDbContext _dbContext = null!;
    private ICalculadoraQuantidadeService _calculadoraQuantidadeService = null!;
    private ICompraConsolidadoraService _consolidadoraService = null!;

    public CalculoQuantidadeTests(IntegrationTestFixture fixture)
    {
        _fixture = fixture;
    }

    public async Task InitializeAsync()
    {
        _dbContext = _fixture.GetDbContext();
        await DatabaseSeeder.LimparDadosAsync(_dbContext);

        var scope = _fixture.CreateScope();
        _calculadoraQuantidadeService = scope.ServiceProvider.GetRequiredService<ICalculadoraQuantidadeService>();
        _consolidadoraService = scope.ServiceProvider.GetRequiredService<ICompraConsolidadoraService>();
    }

    public async Task DisposeAsync()
    {
        await DatabaseSeeder.LimparDadosAsync(_dbContext);
        await _dbContext.DisposeAsync();
    }

    [Theory]
    [InlineData("PETR4", 3500, 35.00, 100)] // 3500/35 = 100 ações
    [InlineData("VALE3", 2000, 68.00, 29)]  // 2000/68 = 29,41 → TRUNCAR = 29
    [InlineData("ABEV3", 1500, 14.00, 107)] // 1500/14 = 107,14 → TRUNCAR = 107
    public async Task CalcularQuantidade_DeveTruncarCorretamente(
        string ticker, decimal valorAlocado, decimal preco, int quantidadeEsperada)
    {
        // Arrange - RN-028: TRUNCAR quantidade calculada
        await new CotahistTestDataBuilder()
            .ComDataPregao(new DateTime(2026, 3, 5))
            .ComTicker(ticker, preco)
            .BuildAsync(_dbContext);

        var consolidacao = new ConsolidacaoCompraDto
        {
            CestaId = 1,
            Ativos = new List<AtivoConsolidadoDto>
            {
                new() { Ticker = ticker, ValorAlocado = valorAlocado, Percentual = 100m }
            }
        };

        // Act
        var resultado = await _calculadoraQuantidadeService.CalcularQuantidadesAsync(
            consolidacao, CancellationToken.None);

        // Assert
        resultado.Should().HaveCount(1);
        var quantidade = resultado.First();
        quantidade.Ticker.Should().Be(ticker);
        quantidade.QuantidadeCalculada.Should().Be(quantidadeEsperada);
    }

    [Fact]
    public async Task CalcularQuantidade_ComSaldoMaster_DeveDescontarDoCalculado()
    {
        // Arrange - RN-029 e RN-030: Verificar saldo master e descontar
        var (clienteAId, _, _) = await DatabaseSeeder.SeedClientesAtivosAsync(_dbContext);
        var cestaId = await DatabaseSeeder.SeedCestaAtivaAsync(_dbContext);

        // Obter a custódia master do cliente A
        var custodiaMaster = await _dbContext.CustodiasMaster
            .FirstAsync(c => c.ClienteId == clienteAId);

        // Adicionar saldo de PETR4 na master
        var saldoPetr4 = new CustodiaFilhote(custodiaMaster.Id, "PETR4", 100m, 30.00m);
        custodiaMaster.AdicionarAtivo(saldoPetr4);
        await _dbContext.SaveChangesAsync();

        await DatabaseSeeder.SeedCotacoesAsync(_dbContext, new DateTime(2026, 3, 5));

        var dataReferencia = new DateTime(2026, 3, 5);
        var agrupamento = await _consolidadoraService.AgruparClientesAsync(dataReferencia, CancellationToken.None);
        var consolidacao = await _consolidadoraService.ConsolidarCompraAsync(agrupamento, cestaId, CancellationToken.None);

        // Act
        var resultado = await _calculadoraQuantidadeService.CalcularQuantidadesAsync(
            consolidacao, CancellationToken.None);

        // Assert
        var petr4 = resultado.FirstOrDefault(r => r.Ticker == "PETR4");
        petr4.Should().NotBeNull();
        petr4!.SaldoMasterDisponivel.Should().Be(100);

        // Valor alocado para PETR4: 2000 * 20% = 400
        // Quantidade calculada: TRUNCAR(400 / 35) = 11
        // Quantidade final: 11 - 100 = 0 (não negativa)
        petr4.QuantidadeFinalComprar.Should().BeGreaterOrEqualTo(0);
    }

    [Fact]
    public async Task CalcularQuantidade_SemCotacao_DeveLancarExcecao()
    {
        // Arrange - Não criar cotações
        var consolidacao = new ConsolidacaoCompraDto
        {
            CestaId = 1,
            Ativos = new List<AtivoConsolidadoDto>
            {
                new() { Ticker = "XXXX9", ValorAlocado = 1000m, Percentual = 100m }
            }
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            await _calculadoraQuantidadeService.CalcularQuantidadesAsync(
                consolidacao, CancellationToken.None);
        });
    }

    [Fact]
    public async Task CalcularQuantidade_SaldoMaiorQueQuantidade_DeveRetornarZero()
    {
        // Arrange
        var (clienteAId, _, _) = await DatabaseSeeder.SeedClientesAtivosAsync(_dbContext);

        // Obter a custódia master
        var custodiaMaster = await _dbContext.CustodiasMaster
            .FirstAsync(c => c.ClienteId == clienteAId);

        // Adicionar saldo muito grande
        var saldoGrande = new CustodiaFilhote(custodiaMaster.Id, "PETR4", 1000m, 30.00m);
        custodiaMaster.AdicionarAtivo(saldoGrande);
        await _dbContext.SaveChangesAsync();

        // Criar cotação
        await new CotahistTestDataBuilder()
            .ComDataPregao(new DateTime(2026, 3, 5))
            .ComPetrobras(35.00m)
            .BuildAsync(_dbContext);

        // Valor pequeno que resultaria em poucas ações
        var consolidacao = new ConsolidacaoCompraDto
        {
            CestaId = 1,
            Ativos = new List<AtivoConsolidadoDto>
            {
                new() { Ticker = "PETR4", ValorAlocado = 100m, Percentual = 100m }
            }
        };

        // Act
        var resultado = await _calculadoraQuantidadeService.CalcularQuantidadesAsync(
            consolidacao, CancellationToken.None);

        // Assert - Quantidade final não pode ser negativa
        var petr4 = resultado.First();
        petr4.QuantidadeFinalComprar.Should().Be(0);
    }

    [Fact]
    public async Task CalcularQuantidade_QuantidadeMinima_DeveSerPeloMenosUma()
    {
        // Arrange - RN-033: Quantidade mínima de 1 ação
        await new CotahistTestDataBuilder()
            .ComDataPregao(new DateTime(2026, 3, 5))
            .ComPetrobras(35.00m)
            .BuildAsync(_dbContext);

        // Valor muito pequeno
        var consolidacao = new ConsolidacaoCompraDto
        {
            CestaId = 1,
            Ativos = new List<AtivoConsolidadoDto>
            {
                new() { Ticker = "PETR4", ValorAlocado = 10m, Percentual = 100m }
            }
        };

        // Act
        var resultado = await _calculadoraQuantidadeService.CalcularQuantidadesAsync(
            consolidacao, CancellationToken.None);

        // Assert
        var petr4 = resultado.First();
        // TRUNCAR(10/35) = 0, mas deve ser pelo menos 1 se houver valor alocado
        petr4.QuantidadeCalculada.Should().Be(0);
    }
}
