using Mma.Client.Domains;
using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations;

public interface IMainView
{
    string IdRoom { get; set; }
    string NameRoom { get; set; }
    string Description { get; set; }
    Slot Slot { get; set; }
    DateOnly Date { get; set; }
    IReadOnlyList<TodaysOccupationViewModel> TodaysOccupations { get; set; }
    RoomViewModel RoomViewModel { get; set; }
    EventViewModel EventViewModel { get; set; }
    ActualRoomOccupationViewModel ActualRoomOccupation { get; set; }


    //les evenements
    event EventHandler<EventArgs> LoadCalendar;
    event EventHandler<EventArgs> LoadActualEvent;
    event EventHandler<EventArgs> AddEvent;
}
