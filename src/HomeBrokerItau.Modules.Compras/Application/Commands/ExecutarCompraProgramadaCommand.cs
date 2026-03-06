using MediatR;

namespace HomeBrokerItau.Modules.Compras.Application.Commands;

public class ExecutarCompraProgramadaCommand : IRequest<Result<ExecucaoCompraResult>>
{
    public DateTime DataReferencia { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}

public class ExecucaoCompraResult
{
    public int TotalClientes { get; set; }
    public decimal ValorTotalConsolidado { get; set; }
    public long CestaId { get; set; }
    public DateTime DataExecucao { get; set; }
    public bool Sucesso { get; set; }
    public int TotalAtivosDistribuidos { get; set; }
    public decimal TotalResiduos { get; set; }
    public int TotalOrdensExecutadas { get; set; }
    public decimal ValorTotalExecutado { get; set; }
}

public class Result<T>
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public T? Value { get; }
    public IEnumerable<string> Errors { get; }

    private Result(bool isSuccess, T? value, IEnumerable<string> errors)
    {
        IsSuccess = isSuccess;
        Value = value;
        Errors = errors;
    }

    public static Result<T> Success(T value) => new(true, value, Array.Empty<string>());
    public static Result<T> Failure(IEnumerable<string> errors) => new(false, default, errors);
}