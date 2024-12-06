namespace Mma.Client.Domains.Exceptions;

/// <summary>
/// This class represents an exception that is thrown when a slot is not valid.
/// </summary>
public class NotAValidSlotException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NotAValidSlotException"/> class.
    /// Constructor.
    /// </summary>
    /// <param name="message">The error message to be display.</param>
    public NotAValidSlotException(string message) : base(message)
    {
    }
}
