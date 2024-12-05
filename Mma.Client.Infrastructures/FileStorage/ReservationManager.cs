using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Mma.Client.Domains;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Infrastructures.FileStorage;

public class ReservationManager
{
    private readonly IUserAndRoomAdo<User> _users;

    public ReservationManager(IUserAndRoomAdo<User> users)
    {
        _users = users;
    }

    public IEnumerable<Reservation> SearchForRoomEvents(ICalendar calendar, string idRoom, DateOnly date)
    {
        var reservations = new List<Reservation>();
        foreach (var calendarEvent in calendar.GetCalendar().Events)
        {
            if (calendarEvent.Location == idRoom && DateOnly.FromDateTime(calendarEvent.DtStart.Date) == date)
            {
                var dateOnly = DateOnly.FromDateTime(calendarEvent.Start.AsSystemLocal.ToLocalTime());
                var startTimeOnly = TimeOnly.FromDateTime(calendarEvent.Start.AsSystemLocal);
                var endTimeOnly = TimeOnly.FromDateTime(calendarEvent.End.AsSystemLocal);

                var reservation = new Reservation(calendarEvent.Location, "", dateOnly, new Slot(startTimeOnly, endTimeOnly), calendarEvent.Description, 0);
                reservations.Add(reservation);
            }
        }

        return reservations;
    }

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
