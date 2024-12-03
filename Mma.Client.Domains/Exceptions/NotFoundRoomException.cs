namespace Mma.Client.Domains.Exceptions;

/// <summary>
/// Exception levée lorsqu'une salle avec l'ID spécifié n'est pas trouvée.
/// </summary>
public class NotFoundRoomException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NotFoundRoomException"/> class.
    /// </summary>
    /// <param name="message">Le message qui décrit l'erreur.</param>
    public NotFoundRoomException(string message) : base(message)
    {
    }
}
