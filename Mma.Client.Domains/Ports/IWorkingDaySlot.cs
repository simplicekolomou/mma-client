namespace Mma.Client.Domains.Ports;

/// <summary>
/// This interface is used to generate slots for a working day.
/// </summary>
public interface IWorkingDaySlot
{
    /// <summary>
    /// This method is used to generate slots for a working day.
    /// </summary>
    /// <param name="start">The start time of working day.</param>
    /// <param name="end">The end time of working day.</param>
    /// <returns>Returns a list of all slots.</returns>
    IEnumerable<Slot> GenerateSlots(TimeOnly start, TimeOnly end);

    /// <summary>
    /// This method is used to generate slots for a working day.
    /// </summary>
    /// <returns>Returns a list of all slots.</returns>
    IEnumerable<Slot> GenerateSlots();
}
