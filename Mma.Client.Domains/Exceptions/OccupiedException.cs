namespace Mma.Client.Domains.Exceptions;

/// <summary>
/// This class represents an exception that is thrown when a resource is already occupied.
/// </summary>
public class OccupiedException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OccupiedException"/> class.
    /// Constructor.
    /// </summary>
    /// <param name="message">The error message.</param>
    public OccupiedException(string message) : base(message)
    {
    }
}
