using HomeBrokerItau.Modules.Compras.Application.DTOs;

namespace HomeBrokerItau.Modules.Compras.Application.Services;

public interface ICalculadoraQuantidadeService
{
    Task<IReadOnlyCollection<QuantidadeAtivoDto>> CalcularQuantidadesAsync(
        ConsolidacaoCompraDto consolidacao,
        CancellationToken cancellationToken);
}
