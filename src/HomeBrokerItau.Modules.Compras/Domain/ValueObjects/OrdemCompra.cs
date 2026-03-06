using HomeBrokerItau.Modules.Compras.Domain.Enums;

namespace HomeBrokerItau.Modules.Compras.Domain.ValueObjects;

public record OrdemCompra
{
    public string Ticker { get; init; } = string.Empty;
    public int Quantidade { get; init; }
    public decimal Preco { get; init; }
    public TipoOrdem Tipo { get; init; }

    public decimal ValorTotal => Quantidade * Preco;
}
