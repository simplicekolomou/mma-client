namespace Mma.Client.Domains.Ports;

public interface IWorkingDaySlot
{
    IEnumerable<Slot> GenerateSlots(TimeOnly start, TimeOnly end);

    IEnumerable<Slot> GenerateSlots();
}
