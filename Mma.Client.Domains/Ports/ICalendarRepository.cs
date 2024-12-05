using Mma.Client.Domains.entities;

namespace Mma.Client.Domains.Ports;

public interface ICalendarRepository
{
    IEnumerable<Event> LoadEventsForRoom(string idRoom, DateOnly date);

    void AddReservationAndServices(Event eventToAdd);
}
