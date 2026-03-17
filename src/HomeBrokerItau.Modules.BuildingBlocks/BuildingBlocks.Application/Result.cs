namespace HomeBrokerItau.Modules.BuildingBlocks.Domain;

/// <summary>
/// Represents an error with a code and message for application flow control.
/// </summary>
public class Error
{
    public string Code { get; }
    public string Message { get; }

    public Error(string code, string message)
    {
        Code = code;
        Message = message;
    }

    public static Error None => new(string.Empty, string.Empty);
}

/// <summary>
/// Represents the result of an operation without a return value.
/// Used for application flow control to indicate success or failure.
/// </summary>
public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public IEnumerable<string> Errors { get; }
    public Error? Error { get; }

    protected Result(bool isSuccess, IEnumerable<string> errors, Error? error = null)
    {
        IsSuccess = isSuccess;
        Errors = errors;
        Error = error;
    }

    public static Result Success() => new(true, Array.Empty<string>());
    public static Result Failure(IEnumerable<string> errors) => new(false, errors);
    public static Result Failure(string error) => new(false, new[] { error });
    public static Result Failure(Error error) => new(false, new[] { error.Message }, error);
}

/// <summary>
/// Represents the result of an operation with a return value of type T.
/// Used for application flow control to indicate success with value or failure.
/// </summary>
public class Result<T> : Result
{
    public T? Value { get; }

    private Result(bool isSuccess, T? value, IEnumerable<string> errors, Error? error = null)
        : base(isSuccess, errors, error)
    {
        Value = value;
    }

    public static Result<T> Success(T value) => new(true, value, Array.Empty<string>());
    public static new Result<T> Failure(IEnumerable<string> errors) => new(false, default, errors);
    public static new Result<T> Failure(string error) => new(false, default, new[] { error });
    public static new Result<T> Failure(Error error) => new(false, default, new[] { error.Message }, error);
}
