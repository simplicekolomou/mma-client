namespace Mma.Client.Domains.Exceptions;

/// <summary>
/// This class represents an exception that is thrown when a user is not found.
/// </summary>
public class NotFoundUserException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NotFoundUserException"/> class.
    /// Constructor.
    /// </summary>
    /// <param name="message">The error message.</param>
    public NotFoundUserException(string message) : base(message)
    {
    }
}
