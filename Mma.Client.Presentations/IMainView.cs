using Mma.Client.Domains;
using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations;

public interface IMainView
{
    string Matricule { get; set; }

    string Description { get; set; }

    Slot Slot { get; set; }

    DateOnly Date { get; set; }

    DateOnly ReservationDate { get; set; }

    string ReservationDescription { get; set; }

    int NbPerson { get; set; }

    Slot ActualSlot { get; set; }

    DateOnly Today { get; set; }

    string MyError { get; set; }

    RoomViewModel RoomViewModel { get; set; }

    EventViewModel EventViewModel { get; set; }

    IList<TimeSlotViewModel> TimeSlotViewModels { get; set; }

    IList<ServiceViewModel> Services { get; set; }

    ISet<int> GetToggleKeys();

    //Les événements
    event EventHandler<EventArgs> AddReservation;

    event EventHandler<EventArgs> DateForTimeSlotViewModelsChanged;
}
