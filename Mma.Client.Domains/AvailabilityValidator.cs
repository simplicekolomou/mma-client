using Mma.Client.Domains.Ports;

namespace Mma.Client.Domains;

/// <summary>
/// This class is responsible for validating the availability of a room for a reservation.
/// </summary>
public class AvailabilityValidator
{
    private readonly IMyCalendar _calendar;

    /// <summary>
    /// Initializes a new instance of the <see cref="AvailabilityValidator"/> class.
    /// This constructor initializes the calendar.
    /// </summary>
    /// <param name="calendar">The calendar.</param>
    public AvailabilityValidator(IMyCalendar calendar)
    {
        _calendar = calendar;
    }

    /// <summary>
    /// This method checks the availability of a room for a reservation.
    /// </summary>
    /// <param name="slots">The list of slot.</param>
    /// <param name="reservationSlot">The reservation slot.</param>
    /// <returns>Returns true if the room is available.</returns>
    public bool CheckRoomAvailabilityForReservation(IDictionary<Slot, Availability> slots, Slot reservationSlot)
    {
        var reservationStartTime = reservationSlot.Start;
        var reservationEndTime = reservationSlot.End;

        foreach (var slot in slots)
        {
            if (IsSlotOverlapping(slot.Key, reservationStartTime, reservationEndTime))
            {
                if (slot.Value != Availability.Available && !IsConsecutiveSlot(slot.Key, reservationStartTime))
                {
                    return false;
                }
            }
        }

        return true;
    }

    private bool IsSlotOverlapping(Slot slot, TimeOnly start, TimeOnly end) => !(slot.End < start || slot.Start > end);

    private bool IsConsecutiveSlot(Slot slot, TimeOnly reservationStartTime) => slot.End.Equals(reservationStartTime);

    /// <summary>
    /// This method returns the calendar.
    /// </summary>
    /// <returns>Returns the calendar.</returns>
    public IMyCalendar GetCalendar() => _calendar;
}
