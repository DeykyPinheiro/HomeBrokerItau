using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Clientes.Domain.Entities;

public class ContaGrafica : Entity
{
    public long ClienteId { get; private set; }
    public string NumeroConta { get; private set; } = string.Empty;
    public string Digito { get; private set; } = string.Empty;
    public DateTime DataAbertura { get; private set; }

    public Cliente Cliente { get; private set; } = null!;

    private ContaGrafica() { }

    public static ContaGrafica Criar(long clienteId)
    {
        var numeroConta = GerarNumeroConta();
        var digito = CalcularDigitoVerificador(numeroConta);

        return new ContaGrafica
        {
            ClienteId = clienteId,
            NumeroConta = numeroConta,
            Digito = digito,
            DataAbertura = DateTime.UtcNow
        };
    }

    private static string GerarNumeroConta()
    {
        var random = new Random();
        var numero = random.Next(100000, 999999);
        return numero.ToString();
    }

    private static string CalcularDigitoVerificador(string numeroConta)
    {
        int soma = 0;
        int peso = 2;

        for (int i = numeroConta.Length - 1; i >= 0; i--)
        {
            soma += (numeroConta[i] - '0') * peso;
            peso = peso == 9 ? 2 : peso + 1;
        }

        int resto = soma % 11;
        int digito = resto < 2 ? 0 : 11 - resto;

        return digito.ToString();
    }
}
