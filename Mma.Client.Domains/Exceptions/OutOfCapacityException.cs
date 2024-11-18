namespace Mma.Client.Domains.Exceptions;

/// <summary>
/// Exception levée lorsque la capacité de la salle n'est pas suffisante.
/// </summary>
public class OutOfCapacityException : Exception
{
    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="OutOfCapacityException"/> avec un message d'erreur spécifié.
    /// </summary>
    /// <param name="message">Le message qui décrit l'erreur.</param>
    public OutOfCapacityException(string message) : base(message)
    {
    }
}
