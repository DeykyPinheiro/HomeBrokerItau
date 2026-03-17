using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Clientes.Domain.Entities;

public class HistoricoAporte : Entity
{
    public long ClienteId { get; private set; }
    public decimal ValorAnterior { get; private set; }
    public decimal ValorNovo { get; private set; }
    public DateTime DataAlteracao { get; private set; }

    public Cliente Cliente { get; private set; } = null!;

    private HistoricoAporte() { }

    public static HistoricoAporte Criar(long clienteId, decimal valorAnterior, decimal valorNovo)
    {
        return new HistoricoAporte
        {
            ClienteId = clienteId,
            ValorAnterior = valorAnterior,
            ValorNovo = valorNovo,
            DataAlteracao = DateTime.UtcNow
        };
    }
}
