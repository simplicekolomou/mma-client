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
    /// <summary>
    /// Classe responsable de la gestion des événements du calendrier.
    /// </summary>
    public class CalendarRepository : ICalendarRepository
    {
        private static readonly ILogger Logger = Log.ForContext<CalendarRepository>();
        private readonly string _filePath;
        private readonly ICalendarLoader _calendarLoader;
        private Calendar? _calendar;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="CalendarRepository"/>.
        /// </summary>
        /// <param name="filePath">Le chemin du fichier de calendrier.</param>
        /// <exception cref="InvalidFilePathException">Lancé si le chemin du fichier est invalide.</exception>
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

        /// <summary>
        /// Charge le calendrier à partir du fichier.
        /// </summary>
        private void LoadCalendar()
        {
            _calendar = _calendarLoader.Load(_filePath);
        }

        /// <summary>
        /// Charge les événements pour une salle donnée à une date spécifique.
        /// </summary>
        /// <param name="idRoom">L'identifiant de la salle.</param>
        /// <param name="date">La date pour laquelle charger les événements.</param>
        /// <returns>Une collection d'événements pour la salle et la date spécifiées.</returns>
        public IEnumerable<Event> LoadEventsForRoom(string idRoom, DateOnly date)
        {
            LoadCalendar();
            var events = new List<Event>();
            SearchForRoomEvents(idRoom, events, date);
            return events;
        }

        /// <summary>
        /// Recherche les événements pour une salle donnée et les ajoute à la liste d'événements.
        /// </summary>
        /// <param name="idRoom">L'identifiant de la salle.</param>
        /// <param name="events">La liste des événements à laquelle ajouter les événements trouvés.</param>
        /// <param name="date">La date pour laquelle rechercher les événements.</param>
        private void SearchForRoomEvents(string idRoom, IList<Event> events, DateOnly date)
        {
            if(_calendar == null)
            {
                return;
            }

            foreach (var calendarEvent in _calendar.Events)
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

        /// <summary>
        /// Ajoute un événement au calendrier.
        /// </summary>
        /// <param name="eventToAdd">L'événement à ajouter.</param>
        public void AddEvent(Event eventToAdd)
        {
            LoadCalendar();
            var newEvent = new CalendarEvent
            {
                Start = new CalDateTime(eventToAdd.Date.ToDateTime(eventToAdd.Slot.Start)),
                End = new CalDateTime(eventToAdd.Date.ToDateTime(eventToAdd.Slot.End)),
                Location = eventToAdd.IdRoom,
                Description = eventToAdd.Description,
                Organizer = new Organizer(eventToAdd.User.Email) { CommonName = eventToAdd.User.Name },
            };

            _calendar?.Events.Add(newEvent);
            if (_calendar != null)
            {
                _calendarLoader.Save(_filePath, _calendar);
            }
        }
    }
}
