namespace HomeBrokerItau.Modules.BuildingBlocks.Domain.ValueObjects;

/// <summary>
/// Value object representing a monetary value. Does not allow negative values.
/// </summary>
public record ValorMonetario : ValueObject
{
    public decimal Valor { get; }

    public ValorMonetario(decimal valor)
    {
        if (valor < 0)
            throw new ArgumentException("Valor monetário não pode ser negativo.", nameof(valor));
        Valor = valor;
    }

    public static ValorMonetario Zero => new(0);

    public ValorMonetario Somar(ValorMonetario other) => new(Valor + other.Valor);

    public ValorMonetario Subtrair(ValorMonetario other)
    {
        var resultado = Valor - other.Valor;
        if (resultado < 0)
            throw new ArgumentException("Resultado da subtração não pode ser negativo.");
        return new ValorMonetario(resultado);
    }

    public override string ToString() => Valor.ToString("C", new System.Globalization.CultureInfo("pt-BR"));
}
