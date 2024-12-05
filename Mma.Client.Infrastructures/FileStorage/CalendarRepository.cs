using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;
using Mma.Client.Infrastructures.exceptions;
using Serilog;

namespace Mma.Client.Infrastructures.FileStorage
{
    /// <summary>
    /// Classe responsable de la gestion des événements du calendrier.
    /// </summary>
    public class CalendarRepository : ICalendarRepository
    {
        private static readonly ILogger Logger = Log.ForContext<CalendarRepository>();
        private readonly string _filePath;
        private readonly CalendarManager _calendarManager;
        private readonly EventManager _eventManager;
        private ICalendar? _calendar;

        public CalendarRepository(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                Logger.Error("Le chemin du fichier est invalide");
                throw new InvalidFilePathException("chemin inexistant");
            }

            _calendarManager = new CalendarManager(Logger);
            _eventManager = new EventManager();
            _filePath = filePath;
        }

        private void LoadCalendar()
        {
            _calendar = _calendarManager.LoadCalendar(_filePath);
        }

        public IEnumerable<Event> LoadEventsForRoom(string idRoom, DateOnly date)
        {
            LoadCalendar();
            return _calendar == null ? Enumerable.Empty<Event>() : _eventManager.SearchForRoomEvents(_calendar, idRoom, date);
        }

        public void AddReservationAndServices(Event eventToAdd)
        {
            LoadCalendar();
            if (_calendar != null)
            {
                _eventManager.AddEvent(_calendar, eventToAdd);
                _calendarManager.SaveCalendar(_filePath, _calendar);
            }
        }
    }
}
