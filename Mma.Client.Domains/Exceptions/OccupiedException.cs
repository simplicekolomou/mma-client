namespace Mma.Client.Domains.Exceptions;

/// <summary>
/// Exception levée lorsque la salle est occupée.
/// </summary>
public class OccupiedException : Exception
{

    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="OccupiedException"/> avec un message d'erreur spécifié.
    /// </summary>
    /// <param name="message">Le message qui décrit l'erreur.</param>
    public OccupiedException(string message) : base(message)
    {
    }
}
