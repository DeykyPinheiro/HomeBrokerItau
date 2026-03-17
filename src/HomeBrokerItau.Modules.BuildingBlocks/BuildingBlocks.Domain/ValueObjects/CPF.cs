using System.Text.RegularExpressions;

namespace HomeBrokerItau.Modules.BuildingBlocks.Domain.ValueObjects;

/// <summary>
/// Value object representing a valid Brazilian CPF (Cadastro de Pessoas Físicas).
/// Validates format and check digits upon creation.
/// </summary>
public record CPF : ValueObject
{
    private static readonly Regex FormatoValido = new(@"^\d{11}$", RegexOptions.Compiled);

    public string Valor { get; private set; } = string.Empty;

    // Construtor para EF Core
    private CPF() { }

    public CPF(string valor)
    {
        string cpfLimpo = valor?.Replace(".", "").Replace("-", "") ?? string.Empty;

        if (!FormatoValido.IsMatch(cpfLimpo))
            throw new ArgumentException("CPF inválido.", nameof(valor));

        if (!TemDigitosVerificadoresValidos(cpfLimpo))
            throw new ArgumentException("CPF inválido.", nameof(valor));

        Valor = cpfLimpo;
    }

    private static bool TemDigitosVerificadoresValidos(string cpf)
    {
        if (cpf.Distinct().Count() == 1) return false;

        int primeiroDigito = CalcularDigito(cpf, 10);
        int segundoDigito = CalcularDigito(cpf, 11);

        return cpf[9] - '0' == primeiroDigito && cpf[10] - '0' == segundoDigito;
    }

    private static int CalcularDigito(string cpf, int pesoInicial)
    {
        int soma = 0;
        for (int i = 0; i < pesoInicial - 1; i++)
            soma += (cpf[i] - '0') * (pesoInicial - i);

        int resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }

    public override string ToString() => Valor;
}
