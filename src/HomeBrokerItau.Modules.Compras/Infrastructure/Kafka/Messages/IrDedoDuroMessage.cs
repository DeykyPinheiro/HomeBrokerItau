namespace HomeBrokerItau.Modules.Compras.Infrastructure.Kafka.Messages;

public record IrDedoDuroMessage
{
    public string Tipo { get; init; } = "IR_DEDO_DURO";
    public long ClienteId { get; init; }
    public string Cpf { get; init; } = string.Empty;
    public string Ticker { get; init; } = string.Empty;
    public string TipoOperacao { get; init; } = string.Empty;
    public int Quantidade { get; init; }
    public decimal PrecoUnitario { get; init; }
    public decimal ValorOperacao { get; init; }
    public decimal Aliquota { get; init; }
    public decimal ValorIR { get; init; }
    public DateTime DataOperacao { get; init; }
}
