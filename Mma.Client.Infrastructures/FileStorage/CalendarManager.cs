using Ical.Net;
using Ical.Net.Serialization;
using Mma.Client.Infrastructures.exceptions;
using Serilog;

namespace Mma.Client.Infrastructures.FileStorage;

/// <summary>
/// This class is responsible for loading and saving the calendar from and to a file.
/// </summary>
public class CalendarManager
{
    private readonly ILogger _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="CalendarManager"/> class.
    /// </summary>
    /// Constructor
    /// <param name="logger">The logger.</param>
    public CalendarManager(ILogger logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// This method loads the calendar from the file.
    /// </summary>
    /// <param name="filePath">The calendar file path.</param>
    /// <returns>Returns an object that abstracts the calendar object from ical.net.</returns>
    /// <exception cref="InvalidFilePathException">The exception raised when the calendar file path is invalid.</exception>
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

    /// <summary>
    /// This method saves the calendar to the file.
    /// </summary>
    /// <param name="filePath">The calendar file path.</param>
    /// <param name="calendar">The calendar object.</param>
    /// <exception cref="IOException">The exception raised when there has been a problem reading or writing the calendar file.</exception>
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
