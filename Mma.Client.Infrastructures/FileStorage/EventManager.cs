using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Mma.Client.Domains;
using Mma.Client.Domains.entities;

namespace Mma.Client.Infrastructures.FileStorage;

public class EventManager
{
    public IEnumerable<Event> SearchForRoomEvents(ICalendar calendar, string idRoom, DateOnly date)
    {
        var events = new List<Event>();
        foreach (var calendarEvent in calendar.GetCalendar().Events)
        {
            if (calendarEvent.Location == idRoom && DateOnly.FromDateTime(calendarEvent.DtStart.Date) == date)
            {
                var dateOnly = DateOnly.FromDateTime(calendarEvent.Start.AsSystemLocal.ToLocalTime());
                var startTimeOnly = TimeOnly.FromDateTime(calendarEvent.Start.AsSystemLocal);
                var endTimeOnly = TimeOnly.FromDateTime(calendarEvent.End.AsSystemLocal);

                var eventItem = new Event(calendarEvent.Location, dateOnly, new Slot(startTimeOnly, endTimeOnly), calendarEvent.Description, new User(string.Empty, calendarEvent.Organizer?.Value?.ToString()?? string.Empty, calendarEvent.Organizer!.CommonName));
                events.Add(eventItem);
            }
        }

        return events;
    }

    public void AddEvent(ICalendar calendar, Event eventToAdd)
    {
        var newEvent = new CalendarEvent
        {
            Start = new CalDateTime(eventToAdd.Date.ToDateTime(eventToAdd.Slot.Start)),
            End = new CalDateTime(eventToAdd.Date.ToDateTime(eventToAdd.Slot.End)),
            Location = eventToAdd.IdRoom,
            Description = eventToAdd.Description,
            Organizer = new Organizer(eventToAdd.User.Email) { CommonName = eventToAdd.User.Name },
        };

        calendar.GetCalendar().Events.Add(newEvent);
    }
}
