namespace Mma.Client.Domains.Exceptions;

/// <summary>
/// Exception levée lorsqu'un utilisateur n'est pas trouvé.
/// </summary>
public class NotFoundUserException : Exception
{
    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="NotFoundUserException"/> avec un message d'erreur spécifié.
    /// </summary>
    /// <param name="message">Le message qui décrit l'erreur.</param>
    public NotFoundUserException(string message) : base(message)
    {
    }
}
