namespace Insurance.Application.Common.Exceptions;

/// <summary>Thrown when an entity referenced by an id cannot be found.</summary>
public class NotFoundException : Exception
{
    public NotFoundException(string name, object key)
        : base($"\"{name}\" ({key}) was not found.")
    {
    }
}
