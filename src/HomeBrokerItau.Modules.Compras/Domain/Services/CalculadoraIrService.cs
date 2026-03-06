using HomeBrokerItau.Modules.Compras.Domain.ValueObjects;

namespace HomeBrokerItau.Modules.Compras.Domain.Services;

public class CalculadoraIrService : ICalculadoraIrService
{
    public const decimal AliquotaIrDedoDuro = 0.00005m; // 0,005%
    public const decimal ValorMinimoIR = 0.01m; // R$ 0,01 mínimo

    public IrDedoDuroCalculo Calcular(decimal valorOperacao)
    {
        var valorCalculado = valorOperacao * AliquotaIrDedoDuro;

        // Arredondamento para 2 casas decimais (banker's rounding)
        var valorArredondado = Math.Round(valorCalculado, 2, MidpointRounding.ToEven);

        // Valor mínimo de R$ 0,01
        var valorFinal = Math.Max(valorArredondado, ValorMinimoIR);

        return new IrDedoDuroCalculo
        {
            ValorOperacao = valorOperacao,
            Aliquota = AliquotaIrDedoDuro,
            ValorIR = valorFinal,
            DataCalculo = DateTime.UtcNow
        };
    }
}
