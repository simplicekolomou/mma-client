using Mma.Client.Domains;

namespace Mma.Client.Presentations.ViewModels;

public class TimeSlotViewModel
{
    public Slot Slot { get; }
    public Availability Availability { get; }

    public TimeSlotViewModel(Slot slot, Availability availability)
    {
        Slot = slot;
        Availability = availability;
    }

    public string Color => Availability switch
    {
        Availability.Available => "#00FF00",
        Availability.Occupied => "#FF0000",
        _ => "#000000"
    };
}
