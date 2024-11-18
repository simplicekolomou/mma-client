namespace Mma.Client.Domains.Exceptions;

/// <summary>
/// Exception levée lorsqu'une salle avec l'ID spécifié n'est pas trouvée.
/// </summary>
public class NotFoundRoomException : Exception
{
    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="NotFoundRoomRoomException"/> avec un message d'erreur spécifié.
    /// </summary>
    /// <param name="message">Le message qui décrit l'erreur.</param>
    public NotFoundRoomException(string message) : base(message)
    {
    }
}
