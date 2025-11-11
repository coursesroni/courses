namespace MindTraining.Domain.Common;

public sealed class Result
{
    private Result(bool succeeded, string? error = null)
    {
        Succeeded = succeeded;
        Error = error;
    }

    public bool Succeeded { get; }

    public string? Error { get; }

    public static Result Success() => new(true);

    public static Result Failure(string error) => new(false, error);
}

public sealed class Result<T>
{
    private Result(bool succeeded, T? value = default, string? error = null)
    {
        Succeeded = succeeded;
        Value = value;
        Error = error;
    }

    public bool Succeeded { get; }

    public T? Value { get; }

    public string? Error { get; }

    public static Result<T> Success(T value) => new(true, value);

    public static Result<T> Failure(string error) => new(false, default, error);
}

