using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Custodia.Domain.Entities;

public class CustodiaMaster : Entity
{
    public long ClienteId { get; private set; }
    public decimal SaldoDisponivel { get; private set; }
    public DateTime DataUltimaAtualizacao { get; private set; }
    public ICollection<CustodiaFilhote> Ativos { get; private set; } = new List<CustodiaFilhote>();

    private CustodiaMaster() { }

    public CustodiaMaster(long clienteId, decimal saldoInicial)
    {
        ClienteId = clienteId;
        SaldoDisponivel = saldoInicial;
        DataUltimaAtualizacao = DateTime.UtcNow;
    }

    public void AtualizarSaldo(decimal novoSaldo)
    {
        SaldoDisponivel = novoSaldo;
        DataUltimaAtualizacao = DateTime.UtcNow;
        SetUpdatedAt();
    }

    public void AdicionarAtivo(CustodiaFilhote ativo)
    {
        Ativos.Add(ativo);
        SetUpdatedAt();
    }
}
