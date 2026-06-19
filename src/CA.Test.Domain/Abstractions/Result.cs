namespace CA.Test.Domain.Abstractions;

public class Result<T>
{
    private Result(T value, Error error)
    {
        if (value is not null && error != Error.None)
        {
            throw new InvalidOperationException();
        }

        if (value is null && error == Error.None)
        {
            throw new InvalidOperationException();
        }

        Value = value;
        Error = error;
    }

    public T? Value { get; }
    public Error Error { get; }
    public bool IsSuccess => Error == Error.None;

    public static Result<T> Success(T value) => new(value, Error.None);
    public static Result<T> Failure(Error error) => new(default!, error);
}