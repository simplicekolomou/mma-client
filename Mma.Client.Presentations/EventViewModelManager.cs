using Mma.Client.Domains;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;
using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations;

/// <summary>
/// This class is responsible for managing the EventViewModel.
/// </summary>
public class EventViewModelManager
{
    private readonly IMyCalendar _myCalendar;
    private readonly IReservationManager _reservationManager;
    private readonly IMainView _view;
    private readonly DateOnly _date;
    private readonly string _idRoom;

    /// <summary>
    /// Initializes a new instance of the <see cref="EventViewModelManager"/> class.
    /// </summary>
    /// <param name="myCalendar">The calendar.</param>
    /// <param name="reservationManager">The reservation manager.</param>
    /// <param name="view">The main view.</param>
    /// <param name="idRoom">The id of room.</param>
    public EventViewModelManager(IMyCalendar myCalendar, IReservationManager reservationManager, IMainView view, string idRoom)
    {
        _idRoom = idRoom;
        _view = view;
        _myCalendar = myCalendar;
        _reservationManager = reservationManager;
        _date = DateOnly.FromDateTime(DateTime.Now);
    }

    /// <summary>
    /// This method initializes the EventViewModel.
    /// </summary>
    public void InitializeEventViewModel()
    {
        EventViewModel eventsViewModel;
        if (_reservationManager.IsWeekend(_date))
        {
            eventsViewModel = new EventViewModel("Fermé tous les week-end", "Ouverture à partir du lundi à 8 : 00", "Aucun");
        }
        else if (_reservationManager.IsWorkingSlot(ActualSlot()))
        {
            SlotViewModel slotViewModel = ActualSlot();
            Slot slot = new Slot(slotViewModel.Start, slotViewModel.End);
            Reservation? reservation = _myCalendar.VerifyAvailability(_idRoom, _date, slot);
            string nextEventSlotFormatted = FormatNextEventSlot(reservation);
            eventsViewModel = CreateEventViewModel(reservation, nextEventSlotFormatted);
        }
        else
        {
            eventsViewModel = new EventViewModel("Fermé", "Ouverture à partir de 8 : 00", "Fin de journée");
        }

        UpdateViewModel(eventsViewModel);
    }

    private void UpdateViewModel(EventViewModel eventsViewModel)
    {
        _view.EventViewModel = eventsViewModel;
        _view.Description = eventsViewModel.Description;

        //_mainPresenterServices.View.Slot = ActualSlot();
        //_mainPresenterServices.View.Date = DateOnly.FromDateTime(DateTime.Now);
    }

    private EventViewModel CreateEventViewModel(Reservation? reservation, string nextEventSlotFormatted)
    {
        return reservation == null
            ? new EventViewModel("Libre", "de " + ActualSlot().Start.ToString("HH:mm") + " à "
                                          + ActualSlot().End.ToString("HH:mm"), nextEventSlotFormatted)
            : new EventViewModel(reservation.Description, "de " + reservation.Slot.Start.ToString("HH:mm") + " à "
                                                          + reservation.Slot.End.ToString("HH:mm"), nextEventSlotFormatted);
    }

    private string FormatNextEventSlot(Reservation? reservation)
    {
        string? nextEventSlot;
        if (reservation != null)
        {
            nextEventSlot = _myCalendar.NextOccupationSlot(reservation.IdRoom, reservation.Date, reservation.Slot);
        }
        else
        {
            SlotViewModel slotViewModel = ActualSlot();
            Slot slot = new Slot(slotViewModel.Start, slotViewModel.End);
            nextEventSlot = _myCalendar.NextOccupationSlot(_idRoom, DateOnly.FromDateTime(DateTime.Now), slot);
        }

        if (string.IsNullOrWhiteSpace(nextEventSlot))
        {
            return "Disponible pour le reste de la journée";
        }

        if (nextEventSlot.Equals("Fin de la journée"))
        {
            return "Fin de journée";
        }

        return "de " + nextEventSlot.Split(":")[0] + ":" + nextEventSlot.Split(":")[1] + " à " + nextEventSlot.Split(":")[2] + ":" + nextEventSlot.Split(":")[3];
    }

    private SlotViewModel ActualSlot()
    {
        var startTime = AdaptSlot(TimeOnly.FromDateTime(DateTime.Now));
        var endTime = startTime.AddMinutes(30);
        return new SlotViewModel(startTime, endTime);
    }

    private TimeOnly AdaptSlot(TimeOnly time) => time.Minute < 30 ? new TimeOnly(time.Hour, 0) : new TimeOnly(time.Hour, 30);
}
