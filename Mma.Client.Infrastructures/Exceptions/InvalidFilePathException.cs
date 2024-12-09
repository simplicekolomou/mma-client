namespace Mma.Client.Infrastructures.exceptions;

/// <summary>
/// Exception thrown when .ics file path is invalid.
/// </summary>
public class InvalidFilePathException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidFilePathException"/> class.
    /// </summary>
    /// <param name="message">The message to be displayed.</param>
    public InvalidFilePathException(string message) : base(message)
    {
    }
}
