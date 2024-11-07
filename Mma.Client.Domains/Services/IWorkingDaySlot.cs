namespace Mma.Client.Domains.Services;

public interface IWorkingDaySlot
{
    IEnumerable<Slot> GenerateSlots(TimeOnly start, TimeOnly end);
    IEnumerable<Slot> GenerateSlots();
}
