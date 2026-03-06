using HomeBrokerItau.Modules.Compras.Application.DTOs;

namespace HomeBrokerItau.Modules.Compras.Application.Services;

public interface IExecutorCompraService
{
    Task<ExecucaoCompraDto> ExecutarComprasAsync(
        ConsolidacaoCompraDto consolidacao,
        DateTime dataReferencia,
        CancellationToken cancellationToken);
}
