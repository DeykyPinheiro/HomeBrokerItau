namespace HomeBrokerItau.Modules.Compras.Application.DTOs;

public record IrDedoDuroDto
{
    public long ClienteId { get; init; }
    public string Cpf { get; init; } = string.Empty;
    public string Ticker { get; init; } = string.Empty;
    public string TipoOperacao { get; init; } = "COMPRA";
    public int Quantidade { get; init; }
    public decimal PrecoUnitario { get; init; }
    public decimal ValorOperacao { get; init; }
    public decimal Aliquota { get; init; }
    public decimal ValorIR { get; init; }
    public DateTime DataOperacao { get; init; }
}
