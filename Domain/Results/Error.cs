using System.Text.Json;

namespace Domain.Results;

public sealed class Error
{
    public Error(string code, string message)
    {
        Code = code;
        Message = message;
    }
    public string Code { get; }
    public string Message { get; }
    internal static Error None => new Error(string.Empty, string.Empty);
    
    public static bool operator !=(Error err1, Error err2)
    {
        return err1.Code != err2.Code || err1.Message != err2.Message;
    }

    public static bool operator ==(Error err1, Error err2)
    {
        return !(err1 != err2);
    }
    
    private bool Equals(Error other)
    {
        return Code == other.Code && Message == other.Message;
    }

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj) || obj is Error other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Code, Message);
    }

    public override string ToString()
    {
        return JsonSerializer.Serialize(this); 
    }

    public static Error Empty()
    {
        return new Error("", "");
    }
}