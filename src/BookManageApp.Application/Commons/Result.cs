namespace BookManageApp.Application.Commons;

public class Result<T>
{
    public bool IsSuccess { get; set; }
    public T? Data { get; set; }
    public string? ErrorMessage { get; set; }
    public List<string> Errors { get; set; } = new List<string>();
    public static Result<T> Success(T data) => new Result<T> { IsSuccess = true, Data = data };
    public static Result<T> Failure(string errorMessage) => new Result<T> { IsSuccess = false, ErrorMessage = errorMessage };
    public static Result<T> Failure(List<string> errors) => new Result<T> { IsSuccess = false, Errors = errors, ErrorMessage = errors.FirstOrDefault() };
}

public class Result
{
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    public List<string> Errors { get; set; } = new List<string>();
    public static Result Success() => new Result { IsSuccess = true };
    public static Result Failure(string errorMessage) => new Result { IsSuccess = false, ErrorMessage = errorMessage };
    public static Result Failure(List<string> errors) => new Result { IsSuccess = false, Errors = errors, ErrorMessage = errors.FirstOrDefault() };
}