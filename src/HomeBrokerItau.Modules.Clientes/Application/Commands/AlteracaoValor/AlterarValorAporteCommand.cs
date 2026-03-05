using MediatR;

namespace HomeBrokerItau.Modules.Clientes.Application.Commands.AlteracaoValor;

public record AlterarValorAporteCommand(
    long ClienteId,
    decimal NovoValorAporte
) : IRequest<Result<Unit>>;

public class Unit
{
    public static readonly Unit Value = new();
    private Unit() { }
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
