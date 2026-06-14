namespace Insurance.Application.Common.Exceptions;

/// <summary>Thrown when an authenticated user lacks permission for an action.</summary>
public class ForbiddenAccessException : Exception
{
    public ForbiddenAccessException(string message = "You do not have permission to perform this action.")
        : base(message)
    {
    }
}
