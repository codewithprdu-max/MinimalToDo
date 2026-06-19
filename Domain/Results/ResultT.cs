namespace Domain.Results;

public class Result<IEntity> : Result  
{
    private readonly IEntity _value;
    
    protected internal Result(IEntity value, bool isSuccess, Error error) : base(isSuccess, error) => _value = value;

    public IEntity Value()
    {
        if (IsFailure)
        {
            throw new InvalidOperationException();
        }

        return _value;
    }

    public static implicit operator Result<IEntity>(IEntity value) => Success(value);

    public ResultAsJson<IEntity> AsJson() => new()
    {
        IsFailure = IsFailure,
        IsSuccess = IsSuccess,
        Error = Error,
        Value = IsSuccess ? Value() : default
    };
}

public sealed class ResultAsJson<T>
{
    public bool IsFailure { get; set; }
    
    public bool IsSuccess { get; set; }
    
    public Error Error {get; set; }

    public T? Value { get; set; }
}
