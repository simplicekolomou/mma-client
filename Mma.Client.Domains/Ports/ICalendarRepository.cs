using Mma.Client.Domains.entities;
using Mma.Client.Domains.Entities;

namespace Mma.Client.Domains.Ports;

public interface ICalendarRepository
{
    IEnumerable<Reservation> LoadEventsForRoom(string idRoom, DateOnly date);

    void AddReservationAndServices(Reservation reservation, ISet<int> services);
}
