namespace HomeBrokerItau.Modules.Compras.Domain.ValueObjects;

public record IrDedoDuroCalculo
{
    public decimal ValorOperacao { get; init; }
    public decimal Aliquota { get; init; }
    public decimal ValorIR { get; init; }
    public DateTime DataCalculo { get; init; }
}
