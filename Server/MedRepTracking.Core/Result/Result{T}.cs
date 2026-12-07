namespace MedRepTracking.Core.Result;

public sealed class Result<T> : Result
{
    public T? Value { get; }

    private Result(T value) : base(true, null)
        => Value = value;

    private Result(Error error) : base(false, error)
    {
    }

    internal static Result<T> FromSuccess(T value) => new(value);

    internal static Result<T> FromError(Error error) => new(error);
}