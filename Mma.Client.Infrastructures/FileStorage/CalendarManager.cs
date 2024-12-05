using Ical.Net;
using Ical.Net.Serialization;
using Mma.Client.Infrastructures.exceptions;
using Serilog;

namespace Mma.Client.Infrastructures.FileStorage;

public class CalendarManager
{
    private readonly ILogger _logger;

    public CalendarManager(ILogger logger)
    {
        _logger = logger;
    }

    public ICalendar? LoadCalendar(string filePath)
    {
        try
        {
            if (!File.Exists(filePath) || new FileInfo(filePath).Length == 0)
            {
                return new AbstractCalendar(new Calendar());
            }

            using (var reader = new StreamReader(filePath))
            {
                var content = reader.ReadToEnd();
                if (string.IsNullOrWhiteSpace(content))
                {
                    return null;
                }

                return new AbstractCalendar(Calendar.Load(content));
            }
        }
        catch (IOException ex)
        {
            _logger.Error($"Erreur lors du chargement du fichier calendrier : {ex.Message}");
            throw new InvalidFilePathException("Erreur de chargement du calendrier" + ex);
        }
    }

    public void SaveCalendar(string filePath, ICalendar calendar)
    {
        try
        {
            using (var writer = new StreamWriter(filePath))
            {
                var serializer = new CalendarSerializer();
                writer.Write(serializer.SerializeToString(((AbstractCalendar)calendar).GetCalendar()));
            }
        }
        catch (Exception ex)
        {
            _logger.Error($"Erreur lors de la sauvegarde du calendrier : {ex.Message}");
            throw new IOException("Erreur de sauvegarde du fichier calendrier", ex);
        }
    }
}
