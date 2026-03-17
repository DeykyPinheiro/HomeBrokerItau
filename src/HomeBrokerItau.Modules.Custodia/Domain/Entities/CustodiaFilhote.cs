using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Custodia.Domain.Entities;

public class CustodiaFilhote : Entity
{
    public long CustodiaMasterId { get; private set; }
    public CustodiaMaster CustodiaMaster { get; private set; } = null!;
    public string Ticker { get; private set; } = string.Empty;
    public decimal Quantidade { get; private set; }
    public decimal PrecoMedio { get; private set; }
    public DateTime DataUltimaCompra { get; private set; }

    private CustodiaFilhote() { }

    public CustodiaFilhote(long custodiaMasterId, string ticker, decimal quantidade, decimal precoMedio)
    {
        CustodiaMasterId = custodiaMasterId;
        Ticker = ticker;
        Quantidade = quantidade;
        PrecoMedio = precoMedio;
        DataUltimaCompra = DateTime.UtcNow;
    }

    public void AtualizarQuantidade(decimal novaQuantidade, decimal novoPrecoMedio)
    {
        Quantidade = novaQuantidade;
        PrecoMedio = novoPrecoMedio;
        DataUltimaCompra = DateTime.UtcNow;
        SetUpdatedAt();
    }
}
