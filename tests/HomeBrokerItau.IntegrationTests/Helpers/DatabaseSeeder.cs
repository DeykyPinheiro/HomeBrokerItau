using HomeBrokerItau.Infrastructure.Persistence;
using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using HomeBrokerItau.Modules.Cotacoes.Domain.Entities;
using HomeBrokerItau.Modules.Cotacoes.Domain.Enums;
using HomeBrokerItau.Modules.Custodia.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeBrokerItau.IntegrationTests.Helpers;

public static class DatabaseSeeder
{
    public static async Task<(long ClienteAId, long ClienteBId, long ClienteCId)> SeedClientesAtivosAsync(HomeBrokerDbContext context)
    {
        // Cliente A: R$ 3.000,00
        var clienteA = Cliente.Criar(
            "12345678901",
            "Cliente A Teste",
            "cliente.a@teste.com",
            3000m);

        // Cliente B: R$ 1.500,00
        var clienteB = Cliente.Criar(
            "23456789012",
            "Cliente B Teste",
            "cliente.b@teste.com",
            1500m);

        // Cliente C: R$ 1.500,00
        var clienteC = Cliente.Criar(
            "34567890123",
            "Cliente C Teste",
            "cliente.c@teste.com",
            1500m);

        if (!clienteA.IsSuccess || !clienteB.IsSuccess || !clienteC.IsSuccess)
        {
            throw new InvalidOperationException("Falha ao criar clientes de teste");
        }

        context.Clientes.Add(clienteA.Value!);
        context.Clientes.Add(clienteB.Value!);
        context.Clientes.Add(clienteC.Value!);

        await context.SaveChangesAsync();

        // Criar custódias master para os clientes
        var custodiaMasterA = new CustodiaMaster(clienteA.Value!.Id, 0);
        var custodiaMasterB = new CustodiaMaster(clienteB.Value!.Id, 0);
        var custodiaMasterC = new CustodiaMaster(clienteC.Value!.Id, 0);

        context.CustodiasMaster.Add(custodiaMasterA);
        context.CustodiasMaster.Add(custodiaMasterB);
        context.CustodiasMaster.Add(custodiaMasterC);

        await context.SaveChangesAsync();

        return (clienteA.Value.Id, clienteB.Value.Id, clienteC.Value.Id);
    }

    public static async Task<long> SeedCestaAtivaAsync(HomeBrokerDbContext context)
    {
        var ativosInput = new List<AtivoCestaInput>
        {
            new("PETR4", 20m, 1),
            new("VALE3", 20m, 2),
            new("ITUB4", 20m, 3),
            new("BBDC4", 20m, 4),
            new("ABEV3", 20m, 5)
        };

        var cesta = Cesta.Criar("Top Five Teste", "Cesta de teste com 5 ativos", ativosInput);

        if (!cesta.IsSuccess)
        {
            throw new InvalidOperationException($"Falha ao criar cesta: {string.Join(", ", cesta.Errors)}");
        }

        context.Cestas.Add(cesta.Value!);
        await context.SaveChangesAsync();

        return cesta.Value!.Id;
    }

    public static async Task SeedCotacoesAsync(HomeBrokerDbContext context, DateTime? dataPregao = null)
    {
        var data = dataPregao ?? DateTime.Now.Date;

        var cotacoes = new List<Cotacao>
        {
            new Cotacao(
                data, "PETR4", TipoMercado.Vista, "02", "PETROBRAS PN",
                35.00m, 35.50m, 34.50m, 35.00m, 35.00m, 1000000, 35000000m, 5000),
            new Cotacao(
                data, "VALE3", TipoMercado.Vista, "02", "VALE ON",
                68.00m, 68.50m, 67.50m, 68.00m, 68.00m, 500000, 34000000m, 3000),
            new Cotacao(
                data, "ITUB4", TipoMercado.Vista, "02", "ITAU UNIBANCO PN",
                32.00m, 32.50m, 31.50m, 32.00m, 32.00m, 800000, 25600000m, 4000),
            new Cotacao(
                data, "BBDC4", TipoMercado.Vista, "02", "BRADESCO PN",
                15.00m, 15.20m, 14.80m, 15.00m, 15.00m, 1200000, 18000000m, 6000),
            new Cotacao(
                data, "ABEV3", TipoMercado.Vista, "02", "AMBEV ON",
                14.00m, 14.20m, 13.80m, 14.00m, 14.00m, 900000, 12600000m, 4500)
        };

        foreach (var cotacao in cotacoes)
        {
            context.Cotacoes.Add(cotacao);
        }

        await context.SaveChangesAsync();
    }

    public static async Task SeedCustodiaMasterAsync(HomeBrokerDbContext context, long custodiaMasterId)
    {
        var custodiaMaster = await context.CustodiasMaster
            .Include(c => c.Ativos)
            .FirstOrDefaultAsync(c => c.Id == custodiaMasterId);

        if (custodiaMaster == null)
        {
            throw new InvalidOperationException($"Custódia master {custodiaMasterId} não encontrada");
        }

        // Adicionar saldo de PETR4: 100 ações
        var petr4 = new HomeBrokerItau.Modules.Custodia.Domain.Entities.CustodiaFilhote(custodiaMasterId, "PETR4", 100m, 30.00m);
        // Adicionar saldo de VALE3: 50 ações
        var vale3 = new HomeBrokerItau.Modules.Custodia.Domain.Entities.CustodiaFilhote(custodiaMasterId, "VALE3", 50m, 60.00m);

        custodiaMaster.AdicionarAtivo(petr4);
        custodiaMaster.AdicionarAtivo(vale3);

        await context.SaveChangesAsync();
    }

    public static async Task LimparDadosAsync(HomeBrokerDbContext context)
    {
        context.DistribuicoesCompra.RemoveRange(context.DistribuicoesCompra);
        context.OrdensCompra.RemoveRange(context.OrdensCompra);
        context.ComprasProgramadas.RemoveRange(context.ComprasProgramadas);
        context.IrDedoDuro.RemoveRange(context.IrDedoDuro);
        context.CustodiasFilhote.RemoveRange(context.CustodiasFilhote);
        context.CustodiasMaster.RemoveRange(context.CustodiasMaster);
        context.Cotacoes.RemoveRange(context.Cotacoes);
        context.AtivosCesta.RemoveRange(context.AtivosCesta);
        context.Cestas.RemoveRange(context.Cestas);
        context.Clientes.RemoveRange(context.Clientes);

        await context.SaveChangesAsync();
    }
}
