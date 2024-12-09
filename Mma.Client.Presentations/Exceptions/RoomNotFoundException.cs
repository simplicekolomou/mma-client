namespace Mma.Client.Presentations.Exceptions;

/// <summary>
/// This class represents the exception thrown when the room you're looking for doesn't exist.
/// </summary>
public class RoomNotFoundException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RoomNotFoundException"/> class.
    /// </summary>
    /// <param name="message">The message to be displayed.</param>
    public RoomNotFoundException(string message) : base(message)
    {
    }
}
