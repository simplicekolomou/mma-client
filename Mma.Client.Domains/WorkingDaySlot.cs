using Mma.Client.Domains.Services;

namespace Mma.Client.Domains;

/// <summary>
/// Représente un générateur de créneaux horaires pour une journée de travail.
/// </summary>
public class WorkingDaySlot : IWorkingDaySlot
{
    /// <summary>
    /// Génère des créneaux horaires entre une heure de début et une heure de fin.
    /// </summary>
    /// <param name="start">L'heure de début.</param>
    /// <param name="end">L'heure de fin.</param>
    /// <returns>Une collection de créneaux horaires.</returns>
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

    /// <summary>
    /// Génère des créneaux horaires pour une journée de travail standard (de 8h00 à 17h00).
    /// </summary>
    /// <returns>Une collection de créneaux horaires.</returns>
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
