using Mma.Client.Domains.Ports;
using Mma.Client.Infrastructures.exceptions;
using Serilog;

namespace Mma.Client.Infrastructures.FileStorage;

/// <summary>
/// Classe abstraite représentant un dépôt CSV générique.
/// </summary>
/// /// <typeparam name="T">The type of elements managed by the repository.</typeparam>
public abstract class CsvRepository<T> : IUserAndRoomAdo<T>
{
    private static readonly ILogger Logger = Log.ForContext<CsvRepository<T>>();
    private readonly string _filePath;

    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="UserAndRoomAdo{T}"/>.
    /// </summary>
    /// <param name="filePath">Le chemin du fichier CSV.</param>
    /// <exception cref="InvalidFilePathException">Lancé si le chemin du fichier est invalide.</exception>
    public CsvRepository(string? filePath)
    {
        if(string.IsNullOrWhiteSpace(filePath))
        {
            Logger.Error("Le chemin du fichier est invalide");
            throw new InvalidFilePathException("chemin inexistant");
        }

        _filePath = filePath;
    }

    /// <summary>
    /// Charge les éléments à partir du fichier CSV.
    /// </summary>
    /// <returns>Une collection d'éléments de type <typeparamref name="T"/>.</returns>
    public IEnumerable<T> GetAll()
    {
        IList<T> elements = new List<T>();
        using (var reader = new StreamReader(_filePath))
        {
            reader.ReadLine();
            string? line = reader.ReadLine();
            while(line != null)
            {
                elements.Add(ParseLine(line));
                line = reader.ReadLine();
            }
        }

        return elements;
    }

    public abstract T? GetById(string id);

    /// <summary>
    /// Analyse une ligne du fichier CSV.
    /// </summary>
    /// <param name="line">La ligne à analyser.</param>
    /// <returns>L'élément de type <typeparamref name="T"/> correspondant à la ligne.</returns>
    public abstract T ParseLine(string line);
}
