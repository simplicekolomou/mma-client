using System;
using System.IO;
using System.Text.RegularExpressions;
using CommandLine;
using Mma.Client.App.Exceptions;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;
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
    [Option('f', "filePath", HelpText = "Chemin du fichier .ics.", SetName = "file")]
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// Identifiant de la salle.
    /// </summary>
    [Option('r', "idRoom", Required = true, HelpText = "Identifiant de la salle.")]
    public string IdRoom { get; set; } = string.Empty;

    /// <summary>
    /// Chaine de connexion.
    /// </summary>
    [Option('c', "connectionString", HelpText = "Chaine de connexion.", SetName = "db")]
    public string ConnectionString { get; set; } = string.Empty;

    /// <summary>
    /// Valide les options fournies.
    /// </summary>
    public void ValidateOptions()
    {
        if (!string.IsNullOrWhiteSpace(FilePath) && !string.IsNullOrWhiteSpace(IdRoom))
        {
            if (!Directory.Exists(FilePath))
            {
                throw new InvalidArgumentsException("Chemin du fichier incorrect.");
            }
        }
        else if (string.IsNullOrWhiteSpace(ConnectionString) || !IsValidUrl(ConnectionString))
        {
            throw new InvalidArgumentsException("Chaines de connexion incorrectes.");
        }
    }

    /// <summary>
    /// Valide l'existence de la salle avant de lancer l'application.
    /// </summary>
    /// <param name="rooms">Instance de IAllRooms pour vérifier les salles.</param>
    /// <param name="idRoom">Identifiant de la salle à valider.</param>
    public void RoomValidator(IUserAndRoomAdo<Room> rooms, string idRoom)
    {
        var room = rooms.GetById(idRoom);
        if (room == null)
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

    /// <summary>
    /// This method checks if the connection string is valid.
    /// </summary>
    /// <param name="url"></param>
    /// <returns>Returns true if the url is valid, false otherwise.</returns>
    public bool IsValidUrl(string url)
    {
        string pattern = @"^Server=(?<server>(\d{1,3}\.){3}\d{1,3});Port=(?<port>\d{1,5});Database=(?<database>\w+);User ID=(?<user>\w+);Password=(?<password>\w+)$";
        return Regex.IsMatch(url, pattern);
    }
}
