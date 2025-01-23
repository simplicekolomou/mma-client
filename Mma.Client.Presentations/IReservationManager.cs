using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations;

public interface IReservationManager
{
    /// <summary>
    /// This method is responsible for processing the reservation.
    /// </summary>
    void ProcessReservation();

    /// <summary>
    /// This method is responsible for checking if the slot is a working slot.
    /// </summary>
    /// <param name="slot">The time slot.</param>
    /// <returns>Returns true if the time slot is between 8h and 17h, false otherwise.</returns>
    bool IsWorkingSlot(SlotViewModel slot);

    /// <summary>
    /// This method is responsible for checking if the date is a weekend.
    /// </summary>
    /// <param name="date">The date of time slot.</param>
    /// <returns>Returns true if the date is week-end, false otherwise.</returns>
    bool IsWeekend(DateOnly date);
}
