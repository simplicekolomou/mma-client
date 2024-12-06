namespace Mma.Client.Domains.Exceptions;

/// <summary>
/// This class represents an exception that is thrown when a capacity is exceeded.
/// </summary>
public class OutOfCapacityException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OutOfCapacityException"/> class.
    /// Constructor.
    /// </summary>
    /// <param name="message">The error message.</param>
    public OutOfCapacityException(string message) : base(message)
    {
    }
}
