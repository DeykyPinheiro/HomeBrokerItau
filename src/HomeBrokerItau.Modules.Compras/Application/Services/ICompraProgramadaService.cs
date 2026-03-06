namespace HomeBrokerItau.Modules.Compras.Application.Services;

public interface ICompraProgramadaService
{
    Task<bool> VerificarIdempotenciaAsync(DateTime dataExecucao, CancellationToken cancellationToken = default);
    Task RegistrarExecucaoAsync(DateTime dataExecucao, string correlationId, CancellationToken cancellationToken = default);
    Task<decimal> CalcularValorAportePorDataAsync(Guid clienteId, DateTime dataReferencia, CancellationToken cancellationToken = default);
}
