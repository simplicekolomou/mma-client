using Mma.Client.Domains.Ports;
using Mma.Client.Infrastructures.exceptions;
using Serilog;

namespace Mma.Client.Infrastructures.FileStorage;

/// <summary>
/// This class is a generic class that manages the reading of a CSV file.
/// </summary>
/// <typeparam name="T">The concrete type.</typeparam>
public abstract class CsvRepository<T> : IUserAndRoomAdo<T>
{
    private static readonly ILogger Logger = Log.ForContext<CsvRepository<T>>();
    private readonly string _filePath;

    /// <summary>
    /// Initializes a new instance of the <see cref="CsvRepository{T}"/> class.
    /// </summary>
    /// <param name="filePath">The csv file path.</param>
    /// <exception cref="InvalidFilePathException">The exception raised when the csv file path is invalid.</exception>
    public CsvRepository(string? filePath)
    {
        if(string.IsNullOrWhiteSpace(filePath))
        {
            Logger.Error("Le chemin du fichier est invalide");
            throw new InvalidFilePathException("chemin inexistant");
        }

        _filePath = filePath;
    }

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
    /// This method analyzes one line of the CSV file.
    /// </summary>
    /// <param name="line">The line to be analyzed.</param>
    /// <returns>the element of type <typeparamref name="T"/> corresponding to the line.</returns>
    public abstract T ParseLine(string line);
}
