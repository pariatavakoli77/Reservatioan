
namespace IdentityAccessManagement.Application.Models;

public class ApplicationResult<T>
{
    public bool IsSuccess { get; private set; }

    public T? Data { get; private set; }

    public string? Error { get; private set; }

    private ApplicationResult()
    {
    }

    public static ApplicationResult<T> Success(T data)
    {
        return new ApplicationResult<T>
        {
            IsSuccess = true,
            Data = data
        };
    }

    public static ApplicationResult<T> Failure(string error)
    {
        return new ApplicationResult<T>
        {
            IsSuccess = false,
            Error = error
        };
    }
}
