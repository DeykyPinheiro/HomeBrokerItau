using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using HomeBrokerItau.Infrastructure.Persistence;
using HomeBrokerItau.IntegrationTests.Fixtures;
using HomeBrokerItau.IntegrationTests.Helpers;
using HomeBrokerItau.Modules.Compras.Application.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HomeBrokerItau.IntegrationTests.Tests.CompraProgramada;

[Collection("CompraProgramada")]
public class IrDedoDuroKafkaTests : IAsyncLifetime
{
    private readonly IntegrationTestFixture _fixture;
    private readonly HttpClient _client;
    private HomeBrokerDbContext _dbContext = null!;
    private const string KafkaTopic = "ir-dedo-duro-test";

    public IrDedoDuroKafkaTests(IntegrationTestFixture fixture)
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
    public async Task ExecutarCompraProgramada_DevePublicarIrDedoDuroNoKafka()
    {
        // Arrange - RN-053, RN-054: IR dedo-duro 0,005% e publicação no Kafka
        await DatabaseSeeder.SeedClientesAtivosAsync(_dbContext);
        await DatabaseSeeder.SeedCestaAtivaAsync(_dbContext);
        await DatabaseSeeder.SeedCotacoesAsync(_dbContext);

        using var consumer = new KafkaConsumerHelper(
            _fixture.KafkaContainer.BootstrapServers,
            KafkaTopic,
            "test-consumer-group");

        var dataReferencia = new DateTime(2026, 3, 5);

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/admin/compras/executar",
            new { DataReferencia = dataReferencia });

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // Assert - Consumir mensagens do Kafka
        var mensagens = await consumer.ConsumeAsync(maxMessages: 50, timeout: TimeSpan.FromSeconds(30));

        mensagens.Should().NotBeEmpty();

        // Validar estrutura das mensagens
        foreach (var mensagem in mensagens)
        {
            mensagem.Should().Contain("valorIr");
            mensagem.Should().Contain("clienteId");
            mensagem.Should().Contain("ticker");
            mensagem.Should().Contain("valorOperacao");
        }
    }

    [Fact]
    public async Task CalcularIrDedoDuro_AliquotaCorreta_DeveSerZeroVirgulaZeroZeroCincoPorcento()
    {
        // Arrange - RN-053: Aliquota 0,005%
        await DatabaseSeeder.SeedClientesAtivosAsync(_dbContext);
        await DatabaseSeeder.SeedCestaAtivaAsync(_dbContext);
        await DatabaseSeeder.SeedCotacoesAsync(_dbContext);

        var dataReferencia = new DateTime(2026, 3, 5);

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/admin/compras/executar",
            new { DataReferencia = dataReferencia });

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // Assert - Verificar IR calculado no banco
        var irs = await _dbContext.IrDedoDuro.ToListAsync();
        irs.Should().NotBeEmpty();

        foreach (var ir in irs)
        {
            // Aliquota deve ser 0,005% = 0,00005
            ir.Aliquota.Should().Be(0.00005m);

            // Valor IR = Valor Base * 0,00005
            var valorEsperado = ir.ValorBase * 0.00005m;
            ir.ValorIr.Should().Be(valorEsperado);
        }
    }

    [Fact]
    public async Task CalcularIrDedoDuro_ExemploNumerico_DeveCalcularCorretamente()
    {
        // Arrange - Exemplo do documento: 8 ações PETR4 a R$ 35,00 = R$ 280,00
        // IR = 280 * 0,005% = R$ 0,014 → R$ 0,01
        var clienteResult = HomeBrokerItau.Modules.Clientes.Domain.Entities.Cliente.Criar(
            "12345678901", "Cliente Teste", "teste@teste.com", 3000m);

        clienteResult.IsSuccess.Should().BeTrue();
        _dbContext.Clientes.Add(clienteResult.Value!);
        await _dbContext.SaveChangesAsync();

        var custodiaMaster = new HomeBrokerItau.Modules.Custodia.Domain.Entities.CustodiaMaster(
            clienteResult.Value!.Id, 0);
        _dbContext.CustodiasMaster.Add(custodiaMaster);
        await _dbContext.SaveChangesAsync();

        // Criar cesta
        var cestaResult = HomeBrokerItau.Modules.Cestas.Domain.Entities.Cesta.Criar(
            "Teste", "Cesta teste",
            new List<Helpers.AtivoCestaInput>
            {
                new("PETR4", 100m, 1)
            }.Cast<HomeBrokerItau.Modules.Cestas.Domain.Entities.AtivoCestaInput>().ToList());

        cestaResult.IsSuccess.Should().BeTrue();
        _dbContext.Cestas.Add(cestaResult.Value!);
        await _dbContext.SaveChangesAsync();

        // Criar cotação
        await new CotahistTestDataBuilder()
            .ComDataPregao(new DateTime(2026, 3, 5))
            .ComPetrobras(35.00m)
            .BuildAsync(_dbContext);

        var dataReferencia = new DateTime(2026, 3, 5);

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/admin/compras/executar",
            new { DataReferencia = dataReferencia });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var irs = await _dbContext.IrDedoDuro.ToListAsync();
        irs.Should().NotBeEmpty();

        // Verificar cálculo: valor * 0,00005
        foreach (var ir in irs)
        {
            var valorCalculado = ir.ValorBase * 0.00005m;
            ir.ValorIr.Should().Be(valorCalculado);
        }
    }

    [Fact]
    public async Task PublicarKafka_MensagemDeveConterCamposObrigatorios()
    {
        // Arrange - RN-056: Mensagem deve conter ClienteId, CPF, Ticker, Valor Operacao, Valor IR, Data
        await DatabaseSeeder.SeedClientesAtivosAsync(_dbContext);
        await DatabaseSeeder.SeedCestaAtivaAsync(_dbContext);
        await DatabaseSeeder.SeedCotacoesAsync(_dbContext);

        using var consumer = new KafkaConsumerHelper(
            _fixture.KafkaContainer.BootstrapServers,
            KafkaTopic,
            "test-fields-group");

        var dataReferencia = new DateTime(2026, 3, 5);

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/admin/compras/executar",
            new { DataReferencia = dataReferencia });

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // Assert
        var mensagens = await consumer.ConsumeAsync(maxMessages: 10, timeout: TimeSpan.FromSeconds(30));
        mensagens.Should().NotBeEmpty();

        var primeiraMensagem = mensagens.First();
        var json = JsonDocument.Parse(primeiraMensagem);

        json.RootElement.TryGetProperty("tipo", out _).Should().BeTrue();
        json.RootElement.TryGetProperty("clienteId", out _).Should().BeTrue();
        json.RootElement.TryGetProperty("ticker", out _).Should().BeTrue();
        json.RootElement.TryGetProperty("valorOperacao", out _).Should().BeTrue();
        json.RootElement.TryGetProperty("aliquota", out _).Should().BeTrue();
        json.RootElement.TryGetProperty("valorIr", out _).Should().BeTrue();
        json.RootElement.TryGetProperty("dataOperacao", out _).Should().BeTrue();
    }

    [Fact]
    public async Task PersistirIrDedoDuro_DeveSalvarNoBancoComStatusPendente()
    {
        // Arrange
        await DatabaseSeeder.SeedClientesAtivosAsync(_dbContext);
        await DatabaseSeeder.SeedCestaAtivaAsync(_dbContext);
        await DatabaseSeeder.SeedCotacoesAsync(_dbContext);

        var dataReferencia = new DateTime(2026, 3, 5);

        // Verificar que não há registros antes
        var irsAntes = await _dbContext.IrDedoDuro.ToListAsync();
        irsAntes.Should().BeEmpty();

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/admin/compras/executar",
            new { DataReferencia = dataReferencia });

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // Assert
        var irsDepois = await _dbContext.IrDedoDuro.ToListAsync();
        irsDepois.Should().NotBeEmpty();

        foreach (var ir in irsDepois)
        {
            ir.ValorBase.Should().BeGreaterThan(0);
            ir.Aliquota.Should().Be(0.00005m);
            ir.ValorIr.Should().BeGreaterThan(0);
        }
    }
}
