namespace Domain.Results;

public class Result
{
    protected Result(bool isSuccess, Error error)
    {
        if (isSuccess && error != Error.None)
        {
            throw new InvalidOperationException();
        }

        if (!isSuccess && error == Error.None)
        {
            throw new InvalidOperationException();
        }

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;
    
    public Error Error { get; }
    
    public static Result Success() => new Result(true, Error.None);
    
    public static Result Failure(Error error) => new Result(false, error);
    
    public static Result<IEntity> Success<IEntity>(IEntity value) => new Result<IEntity>(value, true, Error.None);
    
    public static Result<IEntity> Failure<IEntity>(Error error) => new Result<IEntity>(default!, false, error);
    
    public ResultAsJson AsJson() => new()
    {
        IsFailure = IsFailure,
        IsSuccess = IsSuccess,
        Error = Error
    };
}

public sealed class ResultAsJson
{
    public bool IsFailure { get; set; }
    
    public bool IsSuccess { get; set; }
    
    public Error Error {get; set; }
}
