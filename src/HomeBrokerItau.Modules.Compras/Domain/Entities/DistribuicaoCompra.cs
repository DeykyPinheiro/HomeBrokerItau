using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Compras.Domain.Entities;

public class DistribuicaoCompra : Entity
{
    public long OrdemCompraId { get; private set; }
    public OrdemCompra OrdemCompra { get; private set; } = null!;
    public long ClienteId { get; private set; }
    public string Ticker { get; private set; } = string.Empty;
    public decimal Quantidade { get; private set; }
    public decimal PrecoUnitario { get; private set; }
    public decimal ValorTotal { get; private set; }
    public decimal IrDedoDuro { get; private set; }

    private DistribuicaoCompra() { }

    public DistribuicaoCompra(long ordemCompraId, long clienteId, string ticker,
        decimal quantidade, decimal precoUnitario, decimal irDedoDuro)
    {
        OrdemCompraId = ordemCompraId;
        ClienteId = clienteId;
        Ticker = ticker;
        Quantidade = quantidade;
        PrecoUnitario = precoUnitario;
        ValorTotal = quantidade * precoUnitario;
        IrDedoDuro = irDedoDuro;
    }
}
