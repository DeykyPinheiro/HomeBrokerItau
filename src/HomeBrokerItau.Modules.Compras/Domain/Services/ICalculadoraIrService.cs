using HomeBrokerItau.Modules.Compras.Domain.ValueObjects;

namespace HomeBrokerItau.Modules.Compras.Domain.Services;

public interface ICalculadoraIrService
{
    IrDedoDuroCalculo Calcular(decimal valorOperacao);
}
