using Mma.Client.Domains.entities;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;
using Mma.Client.Infrastructures.exceptions;
using Serilog;

namespace Mma.Client.Infrastructures.FileStorage
{
    /// <summary>
    /// This class is responsible for managing the calendar repository.
    /// </summary>
    public class CalendarRepository : ICalendarRepository
    {
        private static readonly ILogger Logger = Log.ForContext<CalendarRepository>();
        private readonly string _filePath;
        private readonly CalendarManager _calendarManager;
        private readonly ReservationManager _reservationManager;
        private ICalendar? _calendar;
        private readonly IUserAndRoomAdo<User> _users;

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarRepository"/> class.
        /// </summary>
        /// <param name="filePath">The calendar file path.</param>
        /// <param name="users">The list of users.</param>
        /// <exception cref="InvalidFilePathException">The exception raised when the calendar file path is invalid.</exception>
        public CalendarRepository(string filePath, IUserAndRoomAdo<User> users)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                Logger.Error("Le chemin du fichier est invalide");
                throw new InvalidFilePathException("chemin inexistant");
            }

            _users = users;
            _calendarManager = new CalendarManager(Logger);
            _reservationManager = new ReservationManager(_users);
            _filePath = filePath;
        }

        private void LoadCalendar()
        {
            _calendar = _calendarManager.LoadCalendar(_filePath);
        }

        public IEnumerable<Reservation> LoadEventsForRoom(string idRoom, DateOnly date)
        {
            LoadCalendar();
            return _calendar == null ? Enumerable.Empty<Reservation>() : _reservationManager.SearchForRoomReservations(_calendar, idRoom, date);
        }

        public void AddReservationAndServices(Reservation reservation, ISet<int> services)
        {
            LoadCalendar();
            if (_calendar != null)
            {
                _reservationManager.AddEvent(_calendar, reservation);
                _calendarManager.SaveCalendar(_filePath, _calendar);
            }
        }
    }
}
