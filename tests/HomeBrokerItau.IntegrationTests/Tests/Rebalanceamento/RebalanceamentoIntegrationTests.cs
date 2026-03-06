using FluentAssertions;
using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Cestas.Domain.Enums;
using HomeBrokerItau.Modules.Rebalanceamento.Application.Commands.RebalancearPorMudancaCesta;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.Entities;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.Enums;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.Services;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.ValueObjects;
using HomeBrokerItau.Modules.Rebalanceamento.Infrastructure.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;
using Moq;

namespace HomeBrokerItau.IntegrationTests.Tests.Rebalanceamento;

public class RebalanceamentoIntegrationTests
{
    private readonly ICalculadoraRebalanceamentoService _calculadoraRebalanceamento;
    private readonly IRebalanceamentoRepository _rebalanceamentoRepository;

    public RebalanceamentoIntegrationTests()
    {
        _calculadoraRebalanceamento = new CalculadoraRebalanceamentoService();
        _rebalanceamentoRepository = new RebalanceamentoRepository();
    }

    [Fact]
    public void AnalisarMudancaCesta_DeveIdentificarAtivosQueSairam()
    {
        // Arrange
        var cestaAnterior = CriarCesta(new[] {
            ("PETR4", 20m, 1),
            ("VALE3", 20m, 2),
            ("ITUB4", 20m, 3),
            ("BBDC4", 20m, 4),
            ("ABEV3", 20m, 5)
        });

        var cestaNova = CriarCesta(new[] {
            ("PETR4", 20m, 1),
            ("VALE3", 20m, 2),
            ("ITUB4", 20m, 3),
            ("WEGE3", 20m, 4),  // BBDC4 saiu
            ("ABEV3", 20m, 5)
        });

        // Act
        var analise = _calculadoraRebalanceamento.AnalisarMudanca(cestaAnterior, cestaNova);

        // Assert
        analise.AtivosSairam.Should().ContainSingle();
        analise.AtivosSairam.Should().Contain("BBDC4");
    }

    [Fact]
    public void AnalisarMudancaCesta_DeveIdentificarAtivosQueEntraram()
    {
        // Arrange
        var cestaAnterior = CriarCesta(new[] {
            ("PETR4", 20m, 1),
            ("VALE3", 20m, 2),
            ("ITUB4", 20m, 3),
            ("BBDC4", 20m, 4),
            ("ABEV3", 20m, 5)
        });

        var cestaNova = CriarCesta(new[] {
            ("PETR4", 20m, 1),
            ("VALE3", 20m, 2),
            ("ITUB4", 20m, 3),
            ("WEGE3", 20m, 4),  // WEGE3 entrou
            ("ABEV3", 20m, 5)
        });

        // Act
        var analise = _calculadoraRebalanceamento.AnalisarMudanca(cestaAnterior, cestaNova);

        // Assert
        analise.AtivosEntraram.Should().ContainSingle();
        analise.AtivosEntraram.Should().Contain("WEGE3");
    }

    [Fact]
    public void AnalisarMudancaCesta_DeveIdentificarAtivosQueMudaramPercentual()
    {
        // Arrange
        var cestaAnterior = CriarCesta(new[] {
            ("PETR4", 20m, 1),
            ("VALE3", 20m, 2),
            ("ITUB4", 20m, 3),
            ("BBDC4", 20m, 4),
            ("ABEV3", 20m, 5)
        });

        var cestaNova = CriarCesta(new[] {
            ("PETR4", 25m, 1),  // Mudou de 20% para 25%
            ("VALE3", 20m, 2),
            ("ITUB4", 20m, 3),
            ("BBDC4", 20m, 4),
            ("ABEV3", 15m, 5)   // Mudou de 20% para 15%
        });

        // Act
        var analise = _calculadoraRebalanceamento.AnalisarMudanca(cestaAnterior, cestaNova);

        // Assert
        analise.AtivosMudaramPercentual.Should().HaveCount(2);
        analise.AtivosMudaramPercentual.Should().Contain(m => m.Ticker == "PETR4" && m.Diferenca == 5m);
        analise.AtivosMudaramPercentual.Should().Contain(m => m.Ticker == "ABEV3" && m.Diferenca == -5m);
    }

    [Fact]
    public void CalcularVendas_AtivoQueSaiu_DeveVender100Porcento()
    {
        // Arrange
        var carteira = new List<PosicaoAtivo>
        {
            new() { Ticker = "PETR4", Quantidade = 100, PrecoMedio = 25m },
            new() { Ticker = "BBDC4", Quantidade = 50, PrecoMedio = 15m }  // Vai sair
        };

        var analise = new AnaliseMudancaCesta
        {
            AtivosSairam = new List<string> { "BBDC4" },
            AtivosEntraram = new List<string>(),
            AtivosMudaramPercentual = new List<MudancaPercentual>(),
            AtivosMantiveram = new List<string> { "PETR4" }
        };

        var cotacoes = new CotacoesDto
        {
            Precos = new Dictionary<string, decimal>
            {
                { "PETR4", 30m },
                { "BBDC4", 18m }
            }
        };

        // Act
        var vendas = _calculadoraRebalanceamento.CalcularVendas(carteira, analise, cotacoes).ToList();

        // Assert
        vendas.Should().ContainSingle();
        var venda = vendas.First();
        venda.Ticker.Should().Be("BBDC4");
        venda.Quantidade.Should().Be(50);  // Vendeu tudo
        venda.PrecoVenda.Should().Be(18m);
        venda.ValorVenda.Should().Be(900m);
        venda.Lucro.Should().Be(150m);  // 50 * (18 - 15)
    }

    [Fact]
    public void CalcularCompras_ComValorDisponivel_DeveDistribuirProporcionalmente()
    {
        // Arrange
        var valorDisponivel = 1000m;

        var analise = new AnaliseMudancaCesta
        {
            AtivosSairam = new List<string>(),
            AtivosEntraram = new List<string> { "WEGE3" },
            AtivosMudaramPercentual = new List<MudancaPercentual>(),
            AtivosMantiveram = new List<string>()
        };

        var cotacoes = new CotacoesDto
        {
            Precos = new Dictionary<string, decimal>
            {
                { "WEGE3", 50m }
            }
        };

        // Act
        var compras = _calculadoraRebalanceamento.CalcularCompras(valorDisponivel, analise, cotacoes).ToList();

        // Assert
        compras.Should().ContainSingle();
        var compra = compras.First();
        compra.Ticker.Should().Be("WEGE3");
        compra.Quantidade.Should().Be(20m);  // 1000 / 50 = 20 (truncado)
        compra.ValorCompra.Should().Be(1000m);
    }

    [Fact]
    public async Task RebalanceamentoRepository_AdicionarERecuperar_DeveFuncionar()
    {
        // Arrange
        var rebalanceamento = RebalanceamentoCesta.Criar(1, 2, DateTime.UtcNow);

        // Act
        await _rebalanceamentoRepository.AdicionarAsync(rebalanceamento);
        var recuperado = await _rebalanceamentoRepository.ObterPorIdAsync(rebalanceamento.Id);

        // Assert
        recuperado.Should().NotBeNull();
        recuperado!.Id.Should().Be(rebalanceamento.Id);
        recuperado.CestaAnteriorId.Should().Be(1);
        recuperado.CestaNovaId.Should().Be(2);
        recuperado.Status.Should().Be(StatusRebalanceamento.Pendente);
    }

    [Fact]
    public void Rebalanceamento_RegistrarOperacaoCliente_DeveAtualizarTotais()
    {
        // Arrange
        var rebalanceamento = RebalanceamentoCesta.Criar(1, 2, DateTime.UtcNow);
        rebalanceamento.IniciarExecucao();

        var vendas = new List<VendaRebalanceamento>
        {
            new() { Ticker = "BBDC4", Quantidade = 50, PrecoVenda = 20m, PrecoMedio = 15m },
            new() { Ticker = "WEGE3", Quantidade = 30, PrecoVenda = 40m, PrecoMedio = 35m }
        };

        var compras = new List<CompraRebalanceamento>
        {
            new() { Ticker = "PETR4", Quantidade = 100, PrecoCompra = 30m }
        };

        // Act
        rebalanceamento.RegistrarOperacaoCliente(1, "Cliente Teste", vendas, compras, 50m);

        // Assert
        rebalanceamento.TotalClientesProcessados.Should().Be(1);
        rebalanceamento.TotalVendasRealizadas.Should().Be(2);
        rebalanceamento.TotalComprasRealizadas.Should().Be(1);
        rebalanceamento.ValorTotalIr.Should().Be(50m);
    }

    [Fact]
    public void Rebalanceamento_Concluir_DeveGerarEvento()
    {
        // Arrange
        var rebalanceamento = RebalanceamentoCesta.Criar(1, 2, DateTime.UtcNow);
        rebalanceamento.IniciarExecucao();

        var vendas = new List<VendaRebalanceamento>
        {
            new() { Ticker = "BBDC4", Quantidade = 50, PrecoVenda = 20m, PrecoMedio = 15m }
        };

        var compras = new List<CompraRebalanceamento>
        {
            new() { Ticker = "PETR4", Quantidade = 100, PrecoCompra = 30m }
        };

        rebalanceamento.RegistrarOperacaoCliente(1, "Cliente Teste", vendas, compras, 50m);

        // Act
        rebalanceamento.ConcluirRebalanceamento();

        // Assert
        rebalanceamento.Status.Should().Be(StatusRebalanceamento.Concluido);
        rebalanceamento.DomainEvents.Should().ContainSingle();
    }

    private static Cesta CriarCesta(IEnumerable<(string Ticker, decimal Percentual, int Ordem)> ativos)
    {
        var inputs = ativos.Select(a => new AtivoCestaInput(a.Ticker, a.Percentual, a.Ordem)).ToList();
        var resultado = Cesta.Criar("Cesta Teste", "Descrição", inputs);
        return resultado.Value!;
    }
}