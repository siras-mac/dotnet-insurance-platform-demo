namespace Insurance.Application.Common.Exceptions;

/// <summary>Thrown when an action conflicts with the current state of a resource (HTTP 409).</summary>
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message)
    {
    }
}
