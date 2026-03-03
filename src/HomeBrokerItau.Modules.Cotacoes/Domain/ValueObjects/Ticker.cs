namespace HomeBrokerItau.Modules.Cotacoes.Domain.ValueObjects;

public sealed class Ticker : IEquatable<Ticker>
{
    public string Valor { get; }

    private Ticker(string valor)
    {
        Valor = valor.ToUpperInvariant().Trim();
    }

    public static Ticker Criar(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException("Ticker não pode ser vazio", nameof(valor));

        if (valor.Length > 12)
            throw new ArgumentException("Ticker não pode ter mais que 12 caracteres", nameof(valor));

        return new Ticker(valor);
    }

    public static Ticker? CriarSilencioso(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            return null;

        return new Ticker(valor);
    }

    public bool Equals(Ticker? other)
    {
        if (other is null) return false;
        return Valor.Equals(other.Valor, StringComparison.OrdinalIgnoreCase);
    }

    public override bool Equals(object? obj) => obj is Ticker other && Equals(other);

    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Valor);

    public override string ToString() => Valor;

    public static implicit operator string(Ticker ticker) => ticker.Valor;
}
