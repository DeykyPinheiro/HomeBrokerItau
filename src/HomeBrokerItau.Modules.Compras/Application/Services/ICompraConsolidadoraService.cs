using HomeBrokerItau.Modules.Compras.Application.DTOs;

namespace HomeBrokerItau.Modules.Compras.Application.Services;

public interface ICompraConsolidadoraService
{
    Task<AgrupamentoCompraDto> AgruparClientesAsync(DateTime dataReferencia, CancellationToken cancellationToken);
    Task<ConsolidacaoCompraDto> ConsolidarCompraAsync(AgrupamentoCompraDto agrupamento, long cestaId, CancellationToken cancellationToken);
}
