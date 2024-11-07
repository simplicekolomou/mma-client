using Mma.Client.Domains.entities;

namespace Mma.Client.Domains.Services;

public interface ICalendarRepository
{
    IEnumerable<Event> LoadEventsForRoom(string idRoom, DateOnly date);

    void AddEvent(Event eventToAdd);
}
