namespace Mma.Client.Domains.Exceptions;

/// <summary>
/// This class represents an exception that is thrown when a room is not found.
/// </summary>
public class NotFoundRoomException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NotFoundRoomException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public NotFoundRoomException(string message) : base(message)
    {
    }
}
