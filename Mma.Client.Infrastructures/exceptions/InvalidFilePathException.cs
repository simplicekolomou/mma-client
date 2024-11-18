namespace Mma.Client.Infrastructures.exceptions;

/// <summary>
/// Exception levée lorsque le chemin du fichier .ics est invalide.
/// </summary>
public class InvalidFilePathException : Exception
{
    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="InvalidFilePathException"/> avec un message d'erreur spécifié.
    /// </summary>
    public InvalidFilePathException(string message) : base(message)
    {
    }
}
