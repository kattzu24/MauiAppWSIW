namespace MauiAppWSIW.Models;

public class Result<T>
{
    public bool IsSuccess { get; private set; }
    public T Data { get; private set; }
    public string ErrorMessage { get; private set; }
    public string ErrorCode { get; private set; }
    public Exception Exception { get; private set; }

    private Result() { }

    public static Result<T> SuccessResult(T data)
    {
        return new Result<T>
        {
            IsSuccess = true,
            Data = data
        };
    }

    public static Result<T> FailureResult(string errorMessage, string errorCode = "")
    {
        return new Result<T>
        {
            IsSuccess = false,
            ErrorMessage = errorMessage,
            ErrorCode = errorCode
        };
    }

    public static Result<T> FailureResult(Exception exception, string errorMessage)
    {
        return new Result<T>
        {
            IsSuccess = false,
            Exception = exception,
            ErrorMessage = errorMessage
        };
    }
}

