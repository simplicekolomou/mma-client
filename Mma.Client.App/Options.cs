using System;
using System.IO;
using CommandLine;
using Mma.Client.App.Exceptions;
using Mma.Client.Domains.Services;
using Mma.Client.Presentations;
using Mma.Client.Presentations.Exceptions;

namespace Mma.Client.App;

/// <summary>
/// Classe représentant les options de l'application.
/// </summary>
public class Options
{
    /// <summary>
    /// Chemin du fichier .ics.
    /// </summary>
    [Option('f', "filePath", Required = true, HelpText = "Chemin du fichier .ics.")]
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// Identifiant de la salle.
    /// </summary>

    [Option('r', "idRoom", Required = true, HelpText = "Identifiant de la salle.")]
    public string IdRoom { get; set; } = string.Empty;

    /// <summary>
    /// Valide les options fournies.
    /// </summary>
    public void ValidateOptions()
    {
        if (string.IsNullOrWhiteSpace(FilePath) || string.IsNullOrWhiteSpace(IdRoom) || !Directory.Exists(FilePath))
        {
            throw new InvalidArgumentsException("Chemin du fichier et/ou identifiant salle incorrect.");
        }
    }

    /// <summary>
    /// Valide l'existence de la salle avant de lancer l'application.
    /// </summary>
    /// <param name="allRooms">Instance de IAllRooms pour vérifier les salles.</param>
    /// <param name="idRoom">Identifiant de la salle à valider.</param>
    public void RoomValidator(IAllRooms allRooms, string idRoom)
    {
        if (allRooms.GetRoomById(idRoom) == null)
        {
            throw new RoomNotFoundException($"La salle avec l'identifiant {idRoom} n'existe pas.");
        }
    }

    /// <summary>
    /// Crée un fichier de calendrier si celui-ci n'existe pas.
    /// </summary>
    /// <param name="filePath">Chemin du fichier à créer.</param>
    public void CreateCalendarFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            try
            {
                File.Create(filePath).Dispose();
            }catch(IOException e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
