using FluentAssertions;
using HomeBrokerItau.Infrastructure.Persistence;
using HomeBrokerItau.IntegrationTests.Fixtures;
using HomeBrokerItau.IntegrationTests.Helpers;
using HomeBrokerItau.Modules.Compras.Application.Services;
using HomeBrokerItau.Modules.Compras.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HomeBrokerItau.IntegrationTests.Tests.CompraProgramada;

public class AgrupamentoConsolidacaoTests : IClassFixture<IntegrationTestFixture>, IAsyncLifetime
{
    private readonly IntegrationTestFixture _fixture;
    private HomeBrokerDbContext _dbContext = null!;
    private ICompraConsolidadoraService _consolidadoraService = null!;

    public AgrupamentoConsolidacaoTests(IntegrationTestFixture fixture)
    {
        _fixture = fixture;
    }

    public async Task InitializeAsync()
    {
        _dbContext = _fixture.GetDbContext();
        await DatabaseSeeder.LimparDadosAsync(_dbContext);

        var scope = _fixture.CreateScope();
        _consolidadoraService = scope.ServiceProvider.GetRequiredService<ICompraConsolidadoraService>();
    }

    public async Task DisposeAsync()
    {
        await DatabaseSeeder.LimparDadosAsync(_dbContext);
        await _dbContext.DisposeAsync();
    }

    [Fact]
    public async Task AgruparClientesAsync_ComTresClientesAtivos_DeveRetornarTotalCorreto()
    {
        // Arrange - RN-024: Agrupamento de clientes ativos
        var (clienteAId, clienteBId, clienteCId) = await DatabaseSeeder.SeedClientesAtivosAsync(_dbContext);
        var dataReferencia = new DateTime(2026, 3, 5);

        // Act
        var resultado = await _consolidadoraService.AgruparClientesAsync(dataReferencia, CancellationToken.None);

        // Assert
        resultado.TotalClientes.Should().Be(3);

        // RN-025: Valor de aporte dividido por 3
        // Cliente A: 3000/3 = 1000
        // Cliente B: 1500/3 = 500
        // Cliente C: 1500/3 = 500
        // Total: 2000
        resultado.ValorTotalConsolidado.Should().Be(2000m);

        resultado.Clientes.Should().HaveCount(3);
        resultado.Clientes.Sum(c => c.ValorAporte).Should().Be(2000m);
    }

    [Fact]
    public async Task AgruparClientesAsync_SemClientesAtivos_DeveRetornarZero()
    {
        // Arrange - nenhum cliente
        var dataReferencia = new DateTime(2026, 3, 5);

        // Act
        var resultado = await _consolidadoraService.AgruparClientesAsync(dataReferencia, CancellationToken.None);

        // Assert
        resultado.TotalClientes.Should().Be(0);
        resultado.ValorTotalConsolidado.Should().Be(0);
        resultado.Clientes.Should().BeEmpty();
    }

    [Fact]
    public async Task AgruparClientesAsync_ClienteInativo_NaoDeveSerIncluido()
    {
        // Arrange
        var clienteAtivo = HomeBrokerItau.Modules.Clientes.Domain.Entities.Cliente.Criar(
            "12345678901", "Cliente Ativo", "ativo@teste.com", 3000m);

        var clienteInativo = HomeBrokerItau.Modules.Clientes.Domain.Entities.Cliente.Criar(
            "23456789012", "Cliente Inativo", "inativo@teste.com", 1500m);

        clienteAtivo.IsSuccess.Should().BeTrue();
        clienteInativo.IsSuccess.Should().BeTrue();

        _dbContext.Clientes.Add(clienteAtivo.Value!);
        _dbContext.Clientes.Add(clienteInativo.Value!);
        await _dbContext.SaveChangesAsync();

        // Cancelar o cliente inativo
        clienteInativo.Value!.Cancelar();
        await _dbContext.SaveChangesAsync();

        // Criar custódias master
        _dbContext.CustodiasMaster.Add(new HomeBrokerItau.Modules.Custodia.Domain.Entities.CustodiaMaster(clienteAtivo.Value!.Id, 0));
        _dbContext.CustodiasMaster.Add(new HomeBrokerItau.Modules.Custodia.Domain.Entities.CustodiaMaster(clienteInativo.Value!.Id, 0));
        await _dbContext.SaveChangesAsync();

        var dataReferencia = new DateTime(2026, 3, 5);

        // Act
        var resultado = await _consolidadoraService.AgruparClientesAsync(dataReferencia, CancellationToken.None);

        // Assert - RN-024: Apenas clientes ativos
        resultado.TotalClientes.Should().Be(1);
        resultado.ValorTotalConsolidado.Should().Be(1000m); // 3000/3
    }

    [Fact]
    public async Task ConsolidarCompraAsync_ComCestaAtiva_DeveDistribuirPorPercentual()
    {
        // Arrange - RN-026: Consolidação de valores
        var (clienteAId, clienteBId, clienteCId) = await DatabaseSeeder.SeedClientesAtivosAsync(_dbContext);
        var cestaId = await DatabaseSeeder.SeedCestaAtivaAsync(_dbContext);

        var dataReferencia = new DateTime(2026, 3, 5);
        var agrupamento = await _consolidadoraService.AgruparClientesAsync(dataReferencia, CancellationToken.None);

        // Act
        var consolidacao = await _consolidadoraService.ConsolidarCompraAsync(agrupamento, cestaId, CancellationToken.None);

        // Assert
        consolidacao.Should().NotBeNull();
        consolidacao.Ativos.Sum(a => a.ValorAlocado).Should().Be(2000m);

        // Cesta tem 5 ativos com 20% cada
        // PETR4: 2000 * 20% = 400
        // VALE3: 2000 * 20% = 400
        // ITUB4: 2000 * 20% = 400
        // BBDC4: 2000 * 20% = 400
        // ABEV3: 2000 * 20% = 400
        consolidacao.Ativos.Should().HaveCount(5);
        consolidacao.Ativos.Sum(a => a.ValorAlocado).Should().Be(2000m);

        foreach (var ativo in consolidacao.Ativos)
        {
            ativo.ValorAlocado.Should().Be(400m);
        }
    }
}
