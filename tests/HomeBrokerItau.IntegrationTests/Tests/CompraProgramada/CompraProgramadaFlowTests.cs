using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using HomeBrokerItau.Infrastructure.Persistence;
using HomeBrokerItau.IntegrationTests.Fixtures;
using HomeBrokerItau.IntegrationTests.Helpers;
using HomeBrokerItau.Modules.Compras.Application.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HomeBrokerItau.IntegrationTests.Tests.CompraProgramada;

public class CompraProgramadaFlowTests : IClassFixture<IntegrationTestFixture>, IAsyncLifetime
{
    private readonly IntegrationTestFixture _fixture;
    private readonly HttpClient _client;
    private HomeBrokerDbContext _dbContext = null!;

    public CompraProgramadaFlowTests(IntegrationTestFixture fixture)
    {
        _fixture = fixture;
        _client = fixture.Factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        _dbContext = _fixture.GetDbContext();
        await DatabaseSeeder.LimparDadosAsync(_dbContext);
    }

    public async Task DisposeAsync()
    {
        await DatabaseSeeder.LimparDadosAsync(_dbContext);
        await _dbContext.DisposeAsync();
    }

    [Fact]
    public async Task ExecutarCompraProgramada_ComClientesAtivos_DeveComprarEDistribuirCorretamente()
    {
        // Arrange - RN-024: Agrupamento de clientes ativos
        var (clienteAId, clienteBId, clienteCId) = await DatabaseSeeder.SeedClientesAtivosAsync(_dbContext);
        var cestaId = await DatabaseSeeder.SeedCestaAtivaAsync(_dbContext);
        await DatabaseSeeder.SeedCotacoesAsync(_dbContext);

        var dataReferencia = new DateTime(2026, 3, 5);

        // Act - Chamar endpoint admin de execução manual
        var response = await _client.PostAsJsonAsync(
            "/api/admin/compras/executar",
            new { DataReferencia = dataReferencia });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var resultado = await response.Content.ReadFromJsonAsync<ExecucaoManualResponseDto>();
        resultado.Should().NotBeNull();
        resultado!.Status.Should().Be("SUCESSO");
        resultado.TotalClientes.Should().Be(3);

        // RN-025: Valor de aporte dividido por 3
        // (3000 + 1500 + 1500) / 3 = 2000
        resultado.ValorTotalConsolidado.Should().Be(2000m);
        resultado.QuantidadeAtivosComprados.Should().Be(5);

        // Verificar compras criadas no banco
        var compras = await _dbContext.ComprasProgramadas
            .Where(c => c.DataProgramada == dataReferencia)
            .ToListAsync();

        compras.Should().HaveCount(3); // 3 clientes

        // Verificar ordens de compra
        var ordens = await _dbContext.OrdensCompra
            .Where(o => o.DataExecucao.Date == dataReferencia.Date)
            .ToListAsync();

        ordens.Should().NotBeEmpty();
    }

    [Fact]
    public async Task ExecutarCompraProgramada_SemClientesAtivos_DeveRetornarSucessoSemCompras()
    {
        // Arrange - não seedar clientes
        await DatabaseSeeder.SeedCestaAtivaAsync(_dbContext);
        await DatabaseSeeder.SeedCotacoesAsync(_dbContext);

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/admin/compras/executar",
            new { DataReferencia = DateTime.Now });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var resultado = await response.Content.ReadFromJsonAsync<ExecucaoManualResponseDto>();
        resultado.Should().NotBeNull();
        resultado!.TotalClientes.Should().Be(0);
        resultado.ValorTotalConsolidado.Should().Be(0);
    }

    [Fact]
    public async Task ExecutarCompraProgramada_DataJaExecutada_DeveRetornar409()
    {
        // Arrange
        await DatabaseSeeder.SeedClientesAtivosAsync(_dbContext);
        await DatabaseSeeder.SeedCestaAtivaAsync(_dbContext);
        await DatabaseSeeder.SeedCotacoesAsync(_dbContext);

        var dataReferencia = new DateTime(2026, 3, 5);

        // Primeira execução
        var primeiraResponse = await _client.PostAsJsonAsync(
            "/api/admin/compras/executar",
            new { DataReferencia = dataReferencia });
        primeiraResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // Act - Segunda execução na mesma data
        var response = await _client.PostAsJsonAsync(
            "/api/admin/compras/executar",
            new { DataReferencia = dataReferencia });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ExecutarCompraProgramada_ApenasUmCliente_DeveReceber100Porcento()
    {
        // Arrange - Apenas 1 cliente
        var clienteResult = HomeBrokerItau.Modules.Clientes.Domain.Entities.Cliente.Criar(
            "99999999999", "Cliente Unico", "unico@teste.com", 3000m);

        clienteResult.IsSuccess.Should().BeTrue();
        _dbContext.Clientes.Add(clienteResult.Value!);
        await _dbContext.SaveChangesAsync();

        // Criar custódia master
        var custodiaMaster = new HomeBrokerItau.Modules.Custodia.Domain.Entities.CustodiaMaster(
            clienteResult.Value!.Id, 0);
        _dbContext.CustodiasMaster.Add(custodiaMaster);
        await _dbContext.SaveChangesAsync();

        await DatabaseSeeder.SeedCestaAtivaAsync(_dbContext);
        await DatabaseSeeder.SeedCotacoesAsync(_dbContext);

        var dataReferencia = new DateTime(2026, 3, 5);

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/admin/compras/executar",
            new { DataReferencia = dataReferencia });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var resultado = await response.Content.ReadFromJsonAsync<ExecucaoManualResponseDto>();
        resultado.Should().NotBeNull();
        resultado!.TotalClientes.Should().Be(1);
        // 3000 / 3 = 1000
        resultado.ValorTotalConsolidado.Should().Be(1000m);
    }

    [Fact]
    public async Task ExecutarCompraProgramada_SemCestaAtiva_DeveRetornarErro()
    {
        // Arrange - Não criar cesta
        await DatabaseSeeder.SeedClientesAtivosAsync(_dbContext);
        await DatabaseSeeder.SeedCotacoesAsync(_dbContext);

        var dataReferencia = new DateTime(2026, 3, 5);

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/admin/compras/executar",
            new { DataReferencia = dataReferencia });

        // Assert - Deve retornar erro de negócio
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
