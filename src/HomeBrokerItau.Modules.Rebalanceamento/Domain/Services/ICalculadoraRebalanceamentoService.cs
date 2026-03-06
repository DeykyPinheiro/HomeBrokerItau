using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.ValueObjects;

namespace HomeBrokerItau.Modules.Rebalanceamento.Domain.Services;

public interface ICalculadoraRebalanceamentoService
{
    AnaliseMudancaCesta AnalisarMudanca(Cesta cestaAnterior, Cesta cestaNova);
    IEnumerable<VendaRebalanceamento> CalcularVendas(IEnumerable<PosicaoAtivo> carteira, AnaliseMudancaCesta analise, CotacoesDto cotacoes);
    IEnumerable<CompraRebalanceamento> CalcularCompras(decimal valorDisponivel, AnaliseMudancaCesta analise, CotacoesDto cotacoes);
}

public class AnaliseMudancaCesta
{
    public List<string> AtivosSairam { get; set; } = new();
    public List<string> AtivosEntraram { get; set; } = new();
    public List<MudancaPercentual> AtivosMudaramPercentual { get; set; } = new();
    public List<string> AtivosMantiveram { get; set; } = new();
}

public class MudancaPercentual
{
    public string Ticker { get; set; } = string.Empty;
    public decimal PercentualAnterior { get; set; }
    public decimal PercentualNovo { get; set; }
    public decimal Diferenca => PercentualNovo - PercentualAnterior;
}

public class PosicaoAtivo
{
    public string Ticker { get; set; } = string.Empty;
    public decimal Quantidade { get; set; }
    public decimal PrecoMedio { get; set; }
}

public class CotacoesDto
{
    public Dictionary<string, decimal> Precos { get; set; } = new();
}
