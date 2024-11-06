using Mma.Client.Domains.Services;
using Mma.Client.Infrastructures.exceptions;
using Serilog;

namespace Mma.Client.Infrastructures;

public abstract class CsvRepository<T> : ICsvRepository<T>
{
    private static readonly ILogger Logger = Log.ForContext<CsvRepository<T>>();
    private readonly string _filePath;

    public CsvRepository(string? filePath)
    {
        if(string.IsNullOrWhiteSpace(filePath))
        {
            Logger.Error("Le chemin du fichier est invalide");
            throw new InvalidFilePathException("chemin inexistant");
        }

        _filePath = filePath;
    }

    public IEnumerable<T> Load()
    {
        IList<T> elements = new List<T>();
        using (var reader = new StreamReader(_filePath))
        {
            reader.ReadLine();
            string line = reader.ReadLine();
            while(line != null)
            {
                elements.Add(ParseLine(line));
                line = reader.ReadLine();
            }
        }

        return elements;
    }

    protected abstract T ParseLine(string line);
}
