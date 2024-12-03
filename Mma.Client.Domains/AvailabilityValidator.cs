using Mma.Client.Domains.Services;

namespace Mma.Client.Domains;

public class AvailabilityValidator
{
    private readonly IMyCalendar _calendar;

    public AvailabilityValidator(IMyCalendar calendar)
    {
        _calendar = calendar;
    }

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

    public IMyCalendar GetCalendar() => _calendar;
}
