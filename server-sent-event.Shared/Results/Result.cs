namespace server_sent_event.Shared.Results;

public class Result<T>
{
    public bool IsSuccess { get; set; }

    public ResultStatus Status { get; set; }

    public string Message { get; set; } = string.Empty;

    public T? Data { get; set; }

    public static Result<T> Success(T data, string message = "Operation completed successfully.")
    {
        return Create(true, ResultStatus.Success, message, data);
    }

    public static Result<T> Failure(string message, T? data = default)
    {
        return Create(false, ResultStatus.Failure, message, data);
    }

    public static Result<T> NotFound(string message)
    {
        return Create(false, ResultStatus.NotFound, message, default);
    }

    public static Result<T> ValidationError(string message)
    {
        return Create(false, ResultStatus.ValidationError, message, default);
    }

    public static Result<T> SystemError(string message = "An unexpected error occurred.")
    {
        return Create(false, ResultStatus.SystemError, message, default);
    }

    private static Result<T> Create(
        bool isSuccess,
        ResultStatus status,
        string message,
        T? data)
    {
        return new Result<T>
        {
            IsSuccess = isSuccess,
            Status = status,
            Message = message,
            Data = data
        };
    }
}
