using Mma.Client.Domains.entities;
using Mma.Client.Domains.Entities;

namespace Mma.Client.Domains.Ports;

public interface IMyCalendar
{
    IDictionary<Slot, Availability> BuildCalendar(string idRoom, DateOnly date);

    Reservation? VerifyAvailability(string idRoom, DateOnly date, Slot slot);

    string? NextOccupationSlot(string idRoom, DateOnly date, Slot? previousSlot);

    bool IsRoomAvailable(string idRoom, Slot slot, DateOnly date);
}
