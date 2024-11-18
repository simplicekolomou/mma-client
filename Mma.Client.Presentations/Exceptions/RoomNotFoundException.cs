namespace Mma.Client.Presentations.Exceptions;

/// <summary>
/// Exception levée lorsque la salle spécifiée n'est pas trouvée.
/// </summary>
public class RoomNotFoundException : Exception
{
    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="RoomNotFoundException"/> avec un message d'erreur spécifié.
    /// </summary>
    /// <param name="message">Le message qui décrit l'erreur.</param>
    public RoomNotFoundException(string message) : base(message)
    {
    }
}
