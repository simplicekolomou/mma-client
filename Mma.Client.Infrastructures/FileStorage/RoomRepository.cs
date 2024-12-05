using Mma.Client.Domains.entities;
using Serilog;

namespace Mma.Client.Infrastructures.FileStorage;

/// <summary>
/// Classe représentant un dépôt pour les salles, basé sur un fichier CSV.
/// </summary>
public class RoomRepository : CsvRepository<Room>
{
    private static readonly ILogger Logger = Log.ForContext<RoomRepository>();

    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="RoomRepository"/> avec le chemin du fichier spécifié.
    /// </summary>
    /// <param name="filePath">Le chemin du fichier CSV contenant les données des salles.</param>
    public RoomRepository(string filePath) : base(filePath)
    {
    }

    public override Room? GetById(string id)
    {
        return GetAll().FirstOrDefault(r => r.IdRoom == id);
    }

    /// <summary>
    /// Analyse une ligne du fichier CSV pour créer une instance de <see cref="Room"/>.
    /// </summary>
    /// <param name="line">La ligne du fichier CSV à analyser.</param>
    /// <returns>Une instance de <see cref="Room"/>.</returns>
    /// <exception cref="IndexOutOfRangeException">Lancé si le nombre de colonnes dans la ligne est incorrect.</exception>
    public override Room ParseLine(string line)
    {
        string[] values = line.Split(',');
        if (values.Length != 3)
        {
            Logger.Information("Le nombre de colonne n'est pas correct");
            throw new IndexOutOfRangeException("Le nombre de colonne n'est pas correct");
        }

        var room = new Room(values[0], values[1], int.Parse(values[2]));
        return room;
    }
}
