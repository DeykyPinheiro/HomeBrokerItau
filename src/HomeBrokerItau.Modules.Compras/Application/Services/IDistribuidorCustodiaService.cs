using HomeBrokerItau.Modules.Compras.Application.DTOs;
using HomeBrokerItau.Modules.Compras.Domain.ValueObjects;

namespace HomeBrokerItau.Modules.Compras.Application.Services;

public interface IDistribuidorCustodiaService
{
    Task<DistribuicaoResultadoDto> DistribuirAcoesAsync(
        IReadOnlyCollection<DistribuicaoCalculada> distribuicoes,
        IReadOnlyCollection<QuantidadeAtivoDto> quantidades,
        CancellationToken cancellationToken);
}
