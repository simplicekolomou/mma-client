using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Mma.Client.Domains;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Infrastructures.FileStorage;

/// <summary>
/// This class is responsible for managing the reservations.
/// </summary>
public class ReservationManager
{
    private readonly IUserAndRoomAdo<User> _users;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReservationManager"/> class.
    /// </summary>
    /// Constructor
    /// <param name="users">The list of users.</param>
    public ReservationManager(IUserAndRoomAdo<User> users)
    {
        _users = users;
    }

    /// <summary>
    /// This method is responsible for searching for the reservations of a room.
    /// </summary>
    /// <param name="calendar">The calendar object.</param>
    /// <param name="idRoom">The id of room.</param>
    /// <param name="date">The date.</param>
    /// <returns>Returns the list of reservations corresponding to the room and for this date.</returns>
    public IEnumerable<Reservation> SearchForRoomReservations(ICalendar calendar, string idRoom, DateOnly date)
    {
        var reservations = new List<Reservation>();
        foreach (var calendarEvent in calendar.GetCalendar().Events)
        {
            if (calendarEvent.Location == idRoom && DateOnly.FromDateTime(calendarEvent.DtStart.Date) == date)
            {
                var dateOnly = DateOnly.FromDateTime(calendarEvent.Start.AsSystemLocal.ToLocalTime());
                var startTimeOnly = TimeOnly.FromDateTime(calendarEvent.Start.AsSystemLocal);
                var endTimeOnly = TimeOnly.FromDateTime(calendarEvent.End.AsSystemLocal);

                var reservation = new Reservation(calendarEvent.Location, string.Empty, dateOnly, new Slot(startTimeOnly, endTimeOnly), calendarEvent.Description, 0);
                reservations.Add(reservation);
            }
        }

        return reservations;
    }

    /// <summary>
    /// This method is responsible for adding a reservation to the calendar.
    /// </summary>
    /// <param name="calendar">The calendar object.</param>
    /// <param name="reservation">The reservation to be added.</param>
    public void AddEvent(ICalendar calendar, Reservation reservation)
    {
        var user = _users.GetById(reservation.Matricule);
        var newEvent = new CalendarEvent
        {
            Start = new CalDateTime(reservation.Date.ToDateTime(reservation.Slot.Start)),
            End = new CalDateTime(reservation.Date.ToDateTime(reservation.Slot.End)),
            Location = reservation.IdRoom,
            Description = reservation.Description,
            Organizer = new Organizer(user?.Email) { CommonName = user?.Name },
        };

        calendar.GetCalendar().Events.Add(newEvent);
    }
}
