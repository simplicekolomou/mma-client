using Mma.Client.Domains.Entities;

namespace Mma.Client.Domains.Ports;

/// <summary>
/// This interface represents the contract for the calendar service.
/// </summary>
public interface IMyCalendar
{
    /// <summary>
    /// This method
    /// </summary>
    /// <param name="idRoom"></param>
    /// <param name="date"></param>
    /// <returns></returns>
    IDictionary<Slot, Availability> BuildCalendar(string idRoom, DateOnly date);

    Reservation? VerifyAvailability(string idRoom, DateOnly date, Slot slot);

    string? NextOccupationSlot(string idRoom, DateOnly date, Slot? previousSlot);

    bool IsRoomAvailable(string idRoom, Slot slot, DateOnly date);
}
