using Mma.Client.Domains;
using Mma.Client.Domains.entities;

namespace Mma.Client.Presentations.ViewModels;

public class EventViewModelBis
{
    private readonly Event _myEvent;

    public EventViewModelBis(Event myEvent)
    {
        _myEvent = myEvent;
    }

    public EventViewModelBis(string idRoom, DateOnly date, Slot slot, string eventDescription, string userName, string userMatricule, string userEmail)
    : this(new Event(idRoom, date, slot, eventDescription, new User(userName, userMatricule, userEmail)))
    {
    }
}
