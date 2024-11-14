using System;
using System.IO;
using CommandLine;
using Mma.Client.App.Exceptions;
using Mma.Client.Domains.Services;
using Mma.Client.Presentations;

namespace Mma.Client.App;

public class Options
{
    [Option('f', "filePath", Required = true, HelpText = "Chemin du fichier .ics.")]
    public string FilePath { get; set; } = string.Empty;

    [Option('r', "idRoom", Required = true, HelpText = "Identifiant de la salle.")]
    public string IdRoom { get; set; } = string.Empty;

    public void ValidateOptions()
    {
        if (string.IsNullOrWhiteSpace(FilePath)|| string.IsNullOrWhiteSpace(IdRoom))
        {
            throw new InvalidArgumentsException("Chemin du fichier et/ou identifiant salle incorrect.");
        }
    }

    public void RoomValidator(IAllRooms allRooms, string idRoom)
    {
        if (allRooms.GetRoomById(idRoom) == null)
        {
            throw new RoomNotFoundException($"La salle avec l'identifiant {idRoom} n'existe pas.");
        }
    }


    public void CreateCalendarFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            try
            {
                File.Create(filePath).Dispose();
            }catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
