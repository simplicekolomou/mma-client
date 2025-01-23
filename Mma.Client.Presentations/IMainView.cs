using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations;

/// <summary>
/// This interface is used to define the contract of the main view.
/// </summary>
public interface IMainView
{
    /// <summary>
    /// Gets or sets the matricule of the user.
    /// </summary>
    string Matricule { get; set; }

    /// <summary>
    /// Gets or sets the description of the RoomViewModel description.
    /// </summary>
    string Description { get; set; }

    /// <summary>
    /// Gets or sets the slot view model of the reservation.
    /// </summary>
    SlotViewModel Slot { get; set; }

    /// <summary>
    /// Gets or sets this property is used to get or set the date of time slot.
    /// </summary>
    DateOnly Date { get; set; }

    /// <summary>
    /// Gets or sets this property is used to get or set the date of the reservation.
    /// </summary>
    DateOnly ReservationDate { get; set; }

    /// <summary>
    /// Gets or sets this property is used to get or set the description of the reservation.
    /// </summary>
    string ReservationDescription { get; set; }

    /// <summary>
    /// Gets or sets this property is used to get or set the number of person.
    /// </summary>
    int NbPerson { get; set; }

    /// <summary>
    /// Gets or sets this property is used to get or set the actual slot view model.
    /// </summary>
    SlotViewModel ActualSlot { get; set; }

    /// <summary>
    /// Gets or sets this property is used to get or set the actual time slot.
    /// </summary>
    DateOnly Today { get; set; }

    /// <summary>
    /// Gets or sets this property is used to get or set the error message.
    /// </summary>
    string MyError { get; set; }

    /// <summary>
    /// Gets or sets this property is used to get or set the RoomViewModel.
    /// </summary>
    RoomViewModel RoomViewModel { get; set; }

    /// <summary>
    /// Gets or sets this property is used to get or set the EventViewModel.
    /// </summary>
    EventViewModel EventViewModel { get; set; }

    /// <summary>
    /// Gets or sets this property is used to get or set the list of TimeSlotViewModel.
    /// </summary>
    IList<TimeSlotViewModel> TimeSlotViewModels { get; set; }

    /// <summary>
    /// Gets or sets this property is used to get or set the list of ServiceViewModel.
    /// </summary>
    IList<ServiceViewModel> Services { get; set; }

    /// <summary>
    /// This method is used to get the list of toggle keys.
    /// </summary>
    /// <returns>Returns a hasSet of int that represents the selected services.</returns>
    ISet<int> GetToggleKeys();

    //Les événements

    /// <summary>
    /// This event is used to notify the presenter that the user wants to add a reservation.
    /// </summary>
    event EventHandler<EventArgs> AddReservation;

    /// <summary>
    /// This event is used to notify the presenter that the user wants to delete a reservation.
    /// </summary>
    event EventHandler<EventArgs> DateForTimeSlotViewModelsChanged;
}
