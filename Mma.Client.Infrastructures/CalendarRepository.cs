using Ical.Net;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Mma.Client.Domains;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Services;
using Mma.Client.Infrastructures.exceptions;
using Serilog;

namespace Mma.Client.Infrastructures
{
    public class CalendarRepository : ICalendarRepository
    {
        private static readonly ILogger Logger = Log.ForContext<CalendarRepository>();
        private readonly string _filePath;
        private readonly ICalendarLoader _calendarLoader;
        private Calendar? _calendar;

        public CalendarRepository(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                Logger.Error("Le chemin du fichier est invalide");
                throw new InvalidFilePathException("chemin inexistant");
            }

            _calendarLoader = new CalendarLoader(Logger);
            _filePath = filePath;
        }

        private void LoadCalendar()
        {
            if (_calendar != null)
            {
                return;
            }

            _calendar = _calendarLoader.Load(_filePath);
        }

        public IEnumerable<Event> LoadEventsForRoom(string idRoom, DateOnly date)
        {
            LoadCalendar();
            if (_calendar == null)
            {
                Logger.Information("Calendrier non chargé");
                throw new InvalidFilePathException("Calendrier non chargé.");
            }

            var events = new List<Event>();
            SearchForRoomEvents(idRoom, events, date);
            return events;
        }

        private void SearchForRoomEvents(string idRoom, IList<Event> events, DateOnly date)
        {
            foreach (var calendarEvent in _calendar!.Events)
            {
                if (calendarEvent.Location == idRoom && DateOnly.FromDateTime(calendarEvent.DtStart.Date) == date)
                {
                    var dateOnly = DateOnly.FromDateTime(calendarEvent.Start.AsSystemLocal.ToLocalTime());
                    var startTimeOnly = TimeOnly.FromDateTime(calendarEvent.Start.AsSystemLocal);
                    var endTimeOnly = TimeOnly.FromDateTime(calendarEvent.End.AsSystemLocal);

                    var eventItem = new Event(calendarEvent.Location, dateOnly,new Slot(startTimeOnly, endTimeOnly), calendarEvent.Description, new User(string.Empty, calendarEvent.Organizer?.Value?.ToString()!, calendarEvent.Organizer!.CommonName));
                    events.Add(eventItem);
                }
            }
        }

        public void AddEvent(Event eventToAdd)
        {
            LoadCalendar();
            if (_calendar == null)
            {
                throw new InvalidFilePathException("Calendrier non chargé.");
            }

            var newEvent = new CalendarEvent
            {
                Start = new CalDateTime(eventToAdd.Date.ToDateTime(eventToAdd.Slot.Start)),
                End = new CalDateTime(eventToAdd.Date.ToDateTime(eventToAdd.Slot.End)),
                Location = eventToAdd.IdRoom,
                Description = eventToAdd.Description,
                Organizer = new Organizer(eventToAdd.User.Email) { CommonName = eventToAdd.User.Name },
            };

            _calendar.Events.Add(newEvent);
            _calendarLoader.Save(_filePath, _calendar);
        }

        private void SaveCalendar()
        {
            if (_calendar == null)
            {
                throw new InvalidFilePathException("Calendrier non chargé.");
            }

            _calendarLoader.Save(_filePath, _calendar);
        }
    }
}
