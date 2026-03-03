namespace HomeBrokerItau.Shared.ValueObjects;

public record Percentual : ValueObject
{
    public decimal Valor { get; private set; }

    // Construtor para EF Core
    private Percentual() { }

    public Percentual(decimal valor)
    {
        if (valor < 0 || valor > 100)
            throw new ArgumentException("Percentual deve estar entre 0 e 100.", nameof(valor));

        Valor = valor;
    }

    public static Percentual Zero => new(0m);

    public Percentual Somar(Percentual outro) => new(Valor + outro.Valor);

    public override string ToString() => $"{Valor:F2}%";
}
