using System.Text.RegularExpressions;

namespace HomeBrokerItau.Modules.BuildingBlocks.Domain.ValueObjects;

/// <summary>
/// Value object representing a valid email address.
/// Validates format and normalizes to lowercase upon creation.
/// </summary>
public record Email : ValueObject
{
    private static readonly Regex EmailValido = new(
        @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
        RegexOptions.Compiled);

    public string Endereco { get; private set; } = string.Empty;

    // Construtor para EF Core
    private Email() { }

    public Email(string endereco)
    {
        if (string.IsNullOrWhiteSpace(endereco))
            throw new ArgumentException("Email é obrigatório.", nameof(endereco));

        if (!EmailValido.IsMatch(endereco))
            throw new ArgumentException("Formato de email inválido.", nameof(endereco));

        Endereco = endereco.ToLowerInvariant();
    }

    public override string ToString() => Endereco;
}
