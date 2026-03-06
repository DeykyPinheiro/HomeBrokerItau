using HomeBrokerItau.Modules.Rebalanceamento.Domain.ValueObjects;

namespace HomeBrokerItau.Modules.Rebalanceamento.Application.Services;

public class CalculadoraIrVendaService : ICalculadoraIrVendaService
{
    public Task<CalculoIrVenda> CalcularIrAsync(long clienteId, IEnumerable<VendaRebalanceamento> vendas, DateTime mesReferencia, CancellationToken cancellationToken)
    {
        var vendasList = vendas.ToList();

        // RN-057: Somar todas as vendas do mês
        var totalVendasMes = vendasList.Sum(v => v.ValorVenda);

        // RN-060: Calcular lucro de cada venda
        var lucroTotal = vendasList.Sum(v => v.Lucro);

        // RN-058: Verificar isenção <= R$ 20.000
        // RN-059: Aplicar 20% sobre lucro se tributado
        // RN-061: Retornar 0 se prejuízo
        decimal valorIr = 0;

        if (totalVendasMes > 20000m && lucroTotal > 0)
        {
            valorIr = lucroTotal * 0.20m;
        }

        var resultado = new CalculoIrVenda
        {
            ClienteId = clienteId,
            TotalVendasMes = totalVendasMes,
            LucroTotal = lucroTotal,
            ValorIr = valorIr
        };

        return Task.FromResult(resultado);
    }
}
