using Mma.Client.Domains.entities;

namespace Mma.Client.Presentations;

public class EventViewModel
{
    private readonly bool isAvailable;
    private readonly Event _eventItem;
    public DateTime SelectedDate { get; set; } = DateTime.Now;

    public EventViewModel(Event eventItem)
    {
        _eventItem = eventItem;
    }

}
