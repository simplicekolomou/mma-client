using Mma.Client.Domains.entities;

namespace Mma.Client.Domains.Services;

public interface IMyCalendar
{
    IDictionary<Slot, Availability> BuildCalendar(string idRoom, DateOnly date);
    Event? VerifyAvailability(string idRoom, DateOnly date, Slot slot);
    string? NextOccupationSlot(string idRoom, DateOnly date, Slot? previousSlot);
    bool IsRoomAvailable(string idRoom, Slot slot, DateOnly date);
}
