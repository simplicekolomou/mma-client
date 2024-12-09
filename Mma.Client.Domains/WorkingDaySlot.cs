using Mma.Client.Domains.Ports;

namespace Mma.Client.Domains;

/// <summary>
/// This class is responsible for generating slots for a working day.
/// </summary>
public class WorkingDaySlot : IWorkingDaySlot
{
    public IEnumerable<Slot> GenerateSlots(TimeOnly start, TimeOnly end)
    {
        var slots = new List<Slot>();
        var current = start;
        while (current < end)
        {
            slots.Add(new Slot(current, current.AddMinutes(30)));
            current = current.AddMinutes(30);
        }

        return slots;
    }

    public IEnumerable<Slot> GenerateSlots()
    {
        var slots = new List<Slot>();
        var current = new TimeOnly(8, 0);
        var end = new TimeOnly(17, 0);
        while (current < end)
        {
            slots.Add(new Slot(current, current.AddMinutes(30)));
            current = current.AddMinutes(30);
        }

        return slots;
    }
}
