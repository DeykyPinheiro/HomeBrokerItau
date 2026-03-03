namespace HomeBrokerItau.Shared.ValueObjects;

public record ValorMonetario : ValueObject
{
    public decimal Valor { get; private set; }

    // Construtor para EF Core
    private ValorMonetario() { }

    public ValorMonetario(decimal valor)
    {
        if (valor < 0)
            throw new ArgumentException("Valor monetário não pode ser negativo.", nameof(valor));

        Valor = valor;
    }

    public static ValorMonetario Zero => new(0m);

    public ValorMonetario Somar(ValorMonetario outro) => new(Valor + outro.Valor);

    public ValorMonetario Subtrair(ValorMonetario outro) => new(Valor - outro.Valor);

    public override string ToString() => Valor.ToString("C2");
}
