using Mma.Client.Domains;
using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations;

public interface IMainView
{
    string? IdRoom { get; set; }

    string? NameRoom { get; set; }

    string Matricule { get; set; }

    string Description { get; set; }

    Slot Slot { get; set; }

    DateOnly Date { get; set; }

    DateOnly ReservationDate { get; set; }

    int NbPerson { get; set; }

    Slot ActualSlot { get; set; }

    DateOnly Today { get; set; }

    string MyError { get; set; }

    RoomViewModel RoomViewModel { get; set; }

    EventViewModel EventViewModel { get; set; }

    IList<TimeSlotViewModel> TimeSlotViewModels { get; set; }

    //les evenements
    //event EventHandler<EventArgs> LoadCalendar;

    //event EventHandler<EventArgs> LoadActualEvent;

    event EventHandler<EventArgs> AddReservation;

    event EventHandler<EventArgs> DateForTimeSlotViewModelsChanged;
}
