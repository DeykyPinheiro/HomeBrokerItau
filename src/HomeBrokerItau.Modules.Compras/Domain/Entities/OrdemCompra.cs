using HomeBrokerItau.Modules.Compras.Domain.Enums;
using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Compras.Domain.Entities;

public class OrdemCompra : Entity
{
    public DateTime DataExecucao { get; private set; }
    public decimal ValorTotalAporte { get; private set; }
    public int QuantidadeClientes { get; private set; }
    public StatusOrdemCompra Status { get; private set; }
    public ICollection<DistribuicaoCompra> Distribuicoes { get; private set; } = new List<DistribuicaoCompra>();

    private OrdemCompra() { }

    public OrdemCompra(decimal valorTotalAporte, int quantidadeClientes)
    {
        DataExecucao = DateTime.UtcNow;
        ValorTotalAporte = valorTotalAporte;
        QuantidadeClientes = quantidadeClientes;
        Status = StatusOrdemCompra.Pendente;
    }

    public void Executar()
    {
        Status = StatusOrdemCompra.Executada;
        SetUpdatedAt();
    }

    public void Cancelar()
    {
        Status = StatusOrdemCompra.Cancelada;
        SetUpdatedAt();
    }

    public void AdicionarDistribuicao(DistribuicaoCompra distribuicao)
    {
        Distribuicoes.Add(distribuicao);
        SetUpdatedAt();
    }
}
