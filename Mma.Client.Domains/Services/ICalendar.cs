using Mma.Client.Domains.entities;

namespace Mma.Client.Domains.Services;

public interface ICalendar
{
    IDictionary<string, IDictionary<Slot, bool>> BuildCalendar(DateOnly date, IEnumerable<Room> rooms);

    IList<Slot> GetSlots();

    Event SearchReservation(DateOnly date, string idRoom, Slot slot);

    bool IsRoomsAvailable(string idRoom, DateOnly date, Slot slot);
}
