namespace MedRepTracking.Core.Result;

/// <summary>
/// Non-generic base of the application result envelope. Exists so pipeline behaviors
/// and the presentation layer can inspect any result without knowing its payload type.
/// </summary>
public abstract class Result
{
    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public Error? Error { get; }

    private protected Result(bool isSuccess, Error? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success() => new SuccessResult();

    public static Result Failure(Error error) => new FailureResult(error);

    public static Result<T> Success<T>(T value) => Result<T>.FromSuccess(value);

    public static Result<T> Failure<T>(Error error) => Result<T>.FromError(error);

    private sealed class SuccessResult : Result
    {
        internal SuccessResult() : base(true, null)
        {
        }
    }

    private sealed class FailureResult : Result
    {
        internal FailureResult(Error error) : base(false, error)
        {
        }
    }
}