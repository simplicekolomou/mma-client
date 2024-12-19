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
    private readonly MainPresenterServices _mainPresenterServices;
    private readonly IMainView _view;
    private readonly DateOnly _date;

    /// <summary>
    /// Initializes a new instance of the <see cref="EventViewModelManager"/> class.
    /// </summary>
    /// <param name="myCalendar">The calendar.</param>
    /// <param name="mainPresenterServices">The main presenter.</param>
    /// <param name="view">The main view.</param>
    public EventViewModelManager(IMyCalendar myCalendar, MainPresenterServices mainPresenterServices, IMainView view)
    {
        _view = view;
        _myCalendar = myCalendar;
        _mainPresenterServices = mainPresenterServices;
        _date = DateOnly.FromDateTime(DateTime.Now);
    }

    /// <summary>
    /// This method initializes the EventViewModel.
    /// </summary>
    public void InitializeEventViewModel()
    {
        EventViewModel eventsViewModel;
        if (_mainPresenterServices.ReservationManager.IsWeekend(_date))
        {
            eventsViewModel = new EventViewModel("Fermé tous les week-end", "Ouverture à partir du lundi à 8 : 00", "Aucun");
        }
        else if (_mainPresenterServices.ReservationManager.IsWorkingSlot(ActualSlot()))
        {
            Reservation? reservation = _myCalendar.VerifyAvailability(_mainPresenterServices.IdRoom, _date, ActualSlot());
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
            ? new EventViewModel("Libre", "de " + ActualSlot().Start.ToString("HH:mm") + " à " + ActualSlot().End.ToString("HH:mm"), nextEventSlotFormatted)
            : new EventViewModel(reservation.Description, "de " + reservation.Slot.Start.ToString("HH:mm") + " à " + reservation.Slot.End.ToString("HH:mm"), nextEventSlotFormatted);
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
            nextEventSlot = _myCalendar.NextOccupationSlot(_mainPresenterServices.IdRoom, DateOnly.FromDateTime(DateTime.Now), ActualSlot());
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

    private Slot ActualSlot()
    {
        var startTime = AdaptSlot(TimeOnly.FromDateTime(DateTime.Now));
        var endTime = startTime.AddMinutes(30);
        return new Slot(startTime, endTime);
    }

    private TimeOnly AdaptSlot(TimeOnly time) => time.Minute < 30 ? new TimeOnly(time.Hour, 0) : new TimeOnly(time.Hour, 30);
}
