using HomeBrokerItau.Infrastructure.Persistence;
using HomeBrokerItau.Modules.Cotacoes.Domain.Entities;
using HomeBrokerItau.Modules.Cotacoes.Domain.Enums;

namespace HomeBrokerItau.IntegrationTests.Helpers;

public class CotahistTestDataBuilder
{
    private readonly List<Cotacao> _cotacoes = new();
    private DateTime _dataPregao = DateTime.Now.Date;

    public CotahistTestDataBuilder ComDataPregao(DateTime data)
    {
        _dataPregao = data.Date;
        return this;
    }

    public CotahistTestDataBuilder ComPetrobras(decimal precoFechamento = 35.00m)
    {
        _cotacoes.Add(new Cotacao(
            _dataPregao, "PETR4", TipoMercado.Vista, "02", "PETROBRAS PN",
            precoFechamento, precoFechamento + 0.50m, precoFechamento - 0.50m,
            precoFechamento, precoFechamento, 1000000, precoFechamento * 1000000, 5000));
        return this;
    }

    public CotahistTestDataBuilder ComVale(decimal precoFechamento = 68.00m)
    {
        _cotacoes.Add(new Cotacao(
            _dataPregao, "VALE3", TipoMercado.Vista, "02", "VALE ON",
            precoFechamento, precoFechamento + 0.50m, precoFechamento - 0.50m,
            precoFechamento, precoFechamento, 500000, precoFechamento * 500000, 3000));
        return this;
    }

    public CotahistTestDataBuilder ComItau(decimal precoFechamento = 32.00m)
    {
        _cotacoes.Add(new Cotacao(
            _dataPregao, "ITUB4", TipoMercado.Vista, "02", "ITAU UNIBANCO PN",
            precoFechamento, precoFechamento + 0.50m, precoFechamento - 0.50m,
            precoFechamento, precoFechamento, 800000, precoFechamento * 800000, 4000));
        return this;
    }

    public CotahistTestDataBuilder ComBradesco(decimal precoFechamento = 15.00m)
    {
        _cotacoes.Add(new Cotacao(
            _dataPregao, "BBDC4", TipoMercado.Vista, "02", "BRADESCO PN",
            precoFechamento, precoFechamento + 0.20m, precoFechamento - 0.20m,
            precoFechamento, precoFechamento, 1200000, precoFechamento * 1200000, 6000));
        return this;
    }

    public CotahistTestDataBuilder ComAmbev(decimal precoFechamento = 14.00m)
    {
        _cotacoes.Add(new Cotacao(
            _dataPregao, "ABEV3", TipoMercado.Vista, "02", "AMBEV ON",
            precoFechamento, precoFechamento + 0.20m, precoFechamento - 0.20m,
            precoFechamento, precoFechamento, 900000, precoFechamento * 900000, 4500));
        return this;
    }

    public CotahistTestDataBuilder ComTicker(string ticker, decimal precoFechamento, string nomeEmpresa = "")
    {
        _cotacoes.Add(new Cotacao(
            _dataPregao, ticker, TipoMercado.Vista, "02",
            string.IsNullOrEmpty(nomeEmpresa) ? ticker : nomeEmpresa,
            precoFechamento, precoFechamento + 0.50m, precoFechamento - 0.50m,
            precoFechamento, precoFechamento, 100000, precoFechamento * 100000, 1000));
        return this;
    }

    public CotahistTestDataBuilder ComCestaPadrao()
    {
        return ComPetrobras()
            .ComVale()
            .ComItau()
            .ComBradesco()
            .ComAmbev();
    }

    public async Task BuildAsync(HomeBrokerDbContext context)
    {
        foreach (var cotacao in _cotacoes)
        {
            context.Cotacoes.Add(cotacao);
        }
        await context.SaveChangesAsync();
    }

    public IReadOnlyCollection<Cotacao> Build()
    {
        return _cotacoes.AsReadOnly();
    }
}
