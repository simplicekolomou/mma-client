using Mma.Client.Domains.Entities;

namespace Mma.Client.Domains.Ports;

/// <summary>
/// This interface represents the contract for the calendar service.
/// </summary>
public interface IMyCalendar
{
    /// <summary>
    /// This method is responsible for building the calendar for a specific room and date.
    /// </summary>
    /// <param name="idRoom">The room's id.</param>
    /// <param name="date">The date.</param>
    /// <returns>Returns a dictionary whose keys are slots and values are room availability (true = available, false occupied).</returns>
    IDictionary<Slot, Availability> BuildCalendar(string idRoom, DateOnly date);

    /// <summary>
    /// This method is responsible for find a reservation of a room in a specific date and slot.
    /// </summary>
    /// <param name="idRoom">The room's id.</param>
    /// <param name="date">The date.</param>
    /// <param name="slot">The slots for which we check availability.</param>
    /// <returns>Returns a reservation if the room is occupied, null otherwise.</returns>
    Reservation? VerifyAvailability(string idRoom, DateOnly date, Slot slot);

    /// <summary>
    /// This method searches for the next occupancy of the current slot.
    /// </summary>
    /// <param name="idRoom">The room's id.</param>
    /// <param name="date">The date.</param>
    /// <param name="previousSlot">The actual slot or previous reservation's slot.</param>
    /// <returns>Returns the next reservation if any, null otherwise.</returns>
    string? NextOccupationSlot(string idRoom, DateOnly date, Slot? previousSlot);

    /// <summary>
    /// This method is responsible for checking if a room is available in a specific date and slot.
    /// </summary>
    /// <param name="idRoom">The room's id.</param>
    /// <param name="slot">The slot for which we check availability.</param>
    /// <param name="date">The date.</param>
    /// <returns>Returns true if the room is available, false otherwise.</returns>
    bool IsRoomAvailable(string idRoom, Slot slot, DateOnly date);
}
