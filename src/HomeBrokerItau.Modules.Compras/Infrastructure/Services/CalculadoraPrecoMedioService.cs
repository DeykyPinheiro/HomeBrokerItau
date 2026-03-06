namespace HomeBrokerItau.Modules.Compras.Infrastructure.Services;

public interface ICalculadoraPrecoMedioService
{
    decimal CalcularPrecoMedio(
        int quantidadeAnterior,
        decimal precoMedioAnterior,
        int quantidadeNova,
        decimal precoUnitarioCompra);
}

public class CalculadoraPrecoMedioService : ICalculadoraPrecoMedioService
{
    public decimal CalcularPrecoMedio(
        int quantidadeAnterior,
        decimal precoMedioAnterior,
        int quantidadeNova,
        decimal precoUnitarioCompra)
    {
        var quantidadeTotal = quantidadeAnterior + quantidadeNova;

        if (quantidadeTotal == 0)
            return 0;

        if (quantidadeAnterior == 0)
            return precoUnitarioCompra;

        var valorTotalAnterior = quantidadeAnterior * precoMedioAnterior;
        var valorTotalNovo = quantidadeNova * precoUnitarioCompra;
        var valorTotal = valorTotalAnterior + valorTotalNovo;

        return valorTotal / quantidadeTotal;
    }
}
