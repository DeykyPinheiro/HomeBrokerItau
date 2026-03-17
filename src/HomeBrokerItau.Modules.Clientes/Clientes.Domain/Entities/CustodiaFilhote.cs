using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Clientes.Domain.Entities;

public class CustodiaFilhote : Entity
{
    public long ClienteId { get; private set; }
    public long ContaGraficaId { get; private set; }
    public decimal Saldo { get; private set; }
    public DateTime DataCriacao { get; private set; }

    public Cliente Cliente { get; private set; } = null!;
    public ContaGrafica ContaGrafica { get; private set; } = null!;

    private CustodiaFilhote() { }

    public static CustodiaFilhote Criar(long clienteId, long contaGraficaId)
    {
        return new CustodiaFilhote
        {
            ClienteId = clienteId,
            ContaGraficaId = contaGraficaId,
            Saldo = 0,
            DataCriacao = DateTime.UtcNow
        };
    }
}
