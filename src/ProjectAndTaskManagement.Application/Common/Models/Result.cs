namespace ProjectAndTaskManagement.Application.Common.Models;

// create anthor one  non-generic Result class for void methods

public class Result
{
    public bool IsSuccess { get; }
    public List<string> Errors { get; }

    protected Result(bool isSuccess, List<string> errors)
    {
        IsSuccess = isSuccess;
        Errors = errors ?? [];
    }

    public static Result Success() => new(true, []);
    public static Result Failure(List<string> errors) => new(false, errors);
    public static Result Failure(string error) => new(false, [error]);
}


public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public List<string> Errors { get; } = new();

    protected Result(bool isSuccess, T? value, List<string> errors)
    {
        IsSuccess = isSuccess;
        Value = value;
        Errors = errors ?? new();
    }

    public static Result<T> Success(T value) => new(true, value, new());
    public static Result<T> Failure(List<string> errors) => new(false, default, errors);
    public static Result<T> Failure(string error) => new(false, default, new List<string> { error });
}
