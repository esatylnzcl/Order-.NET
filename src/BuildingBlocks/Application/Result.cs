using System.Text.Json.Serialization;

namespace BuildingBlocks.Application;

public class Result
{
    public bool IsSuccess { get; init; }
    public string Error { get; init; } = string.Empty;
    
    [JsonIgnore]
    public bool IsFailure => !IsSuccess;

    [JsonConstructor]
    public Result(bool isSuccess, string error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    protected Result() { }

    public static Result Success() => new(true, string.Empty);
    public static Result Failure(string error) => new(false, error);
    public static Result<T> Success<T>(T value) => new(value, true, string.Empty);
    public static Result<T> Failure<T>(string error) => new(default!, false, error);
}

public class Result<T> : Result
{
    public T Value { get; init; } = default!;

    [JsonConstructor]
    public Result(T value, bool isSuccess, string error) : base(isSuccess, error)
    {
        Value = value;
    }

    public Result() { }
}
