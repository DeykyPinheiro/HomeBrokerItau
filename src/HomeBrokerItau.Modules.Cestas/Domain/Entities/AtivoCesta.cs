using HomeBrokerItau.Shared.Domain;

namespace HomeBrokerItau.Modules.Cestas.Domain.Entities;

public class AtivoCesta : Entity
{
    public long CestaId { get; private set; }
    public Cesta Cesta { get; private set; } = null!;
    public string Ticker { get; private set; } = string.Empty;
    public decimal PercentualAlocacao { get; private set; }
    public int Ordem { get; private set; }

    private AtivoCesta() { }

    public AtivoCesta(long cestaId, string ticker, decimal percentualAlocacao, int ordem)
    {
        CestaId = cestaId;
        Ticker = ticker;
        PercentualAlocacao = percentualAlocacao;
        Ordem = ordem;
    }
}
