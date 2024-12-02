using Mma.Client.Domains;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Exceptions;
using Mma.Client.Domains.Services;
using Mma.Client.Presentations.Exceptions;
using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations;

/// <summary>
/// Classe principale pour gérer les présentations.
/// </summary>
public class MainPresenter
{
    private readonly IMainView _view;
    private readonly string _idRoom;
    private readonly IMyCalendar _myCalendar;
    private readonly IAllRooms _allRooms;
    private IReservationRequest _reservationRequest;

    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="MainPresenter"/>.
    /// </summary>
    /// <param name="view">L'interface de la vue principale.</param>
    /// <param name="myCalendar">Le calendrier utilisé pour les réservations.</param>
    /// <param name="allRooms">Toutes les salles disponibles.</param>
    /// <param name="request">La demande de réservation.</param>
    /// <param name="idRoom">L'ID de la salle.</param>
    public MainPresenter(IMainView view, IMyCalendar myCalendar, IAllRooms allRooms, IReservationRequest request, string idRoom)
    {
        _view = view;
        _myCalendar = myCalendar;
        _allRooms = allRooms;
        _reservationRequest = request;
        _idRoom = idRoom;
        _view.TimeSlotViewModels = new List<TimeSlotViewModel>();
        _view.AddReservation += (sender, args) => OnAddEvent();
        _view.DateForTimeSlotViewModelsChanged += (sender, args) => OnDateForTimeSlotViewModelsChanged();
    }

    /// <summary>
    /// Lance l'initialisation des ViewModels et charge les créneaux horaires pour la date actuelle.
    /// </summary>
    public void Launch()
    {
        InitializeRoomViewModel();
        InitializeEventViewModel();
        IntializeTimeSlotViewModels();
        LoadTimeSlotViewModelsForDate(_view.Date);
    }

    /// <summary>
    /// Initialise le ViewModel de la salle.
    /// </summary>
    public void InitializeRoomViewModel()
    {
        Room? room = _allRooms.GetRoomById(_idRoom);
        if (room == null)
        {
            throw new RoomNotFoundException($"Room with ID {_idRoom} does not exist.");
        }

        _view.RoomViewModel = new RoomViewModel(room.IdRoom, room.Name);
    }

    /// <summary>
    /// Initialise les ViewModels des créneaux horaires.
    /// </summary>
    public void IntializeTimeSlotViewModels()
    {
        if(IsWeekend(_view.Date))
        {
            _view.MyError = "Impossible de réserver un week-end";
            return;
        }

        var slotsAvailabilities = _myCalendar.BuildCalendar(_idRoom, _view.Date);
        foreach (var slot in slotsAvailabilities)
        {
            if (slot.Value == Availability.Available)
            {
                _view.TimeSlotViewModels.Add(new TimeSlotViewModel(slot.Key.Start.ToString(), Availability.Available));
            }
            else
            {
                _view.TimeSlotViewModels.Add(new TimeSlotViewModel(slot.Key.Start.ToString(), Availability.Occupied));
            }
        }
    }

    /// <summary>
    /// Gère le changement de date pour les ViewModels des créneaux horaires.
    /// </summary>
    public void OnDateForTimeSlotViewModelsChanged()
    {
        LoadTimeSlotViewModelsForDate(_view.Date);
    }

    /// <summary>
    /// Gère l'ajout d'un événement.
    /// </summary>
    public void OnAddEvent()
    {
        if(IsWeekend(_view.ReservationDate))
        {
            _view.MyError = "Impossible de réserver un week-end";
            return;
        }

        _view.MyError = string.Empty;
        {
            Reservation reservation = new Reservation(_idRoom, _view.Matricule, _view.ReservationDate, _view.Slot, _view.ReservationDescription, _view.NbPerson);
            ProcessReservation(reservation);
        }

        ClearView();
    }

    /// <summary>
    /// Réinitialise les champs de la vue.
    /// </summary>
    private void ClearView()
    {
        _view.ReservationDescription = string.Empty;
        _view.NbPerson = 1;
        _view.Matricule = string.Empty;
    }

    /// <summary>
    /// Traite la réservation.
    /// </summary>
    /// <param name="reservation">La réservation à traiter.</param>
    private void ProcessReservation(Reservation reservation)
    {
        try
        {
            if (_reservationRequest.IsValidReservation(reservation))
            {
                _reservationRequest.AddReservation(reservation);
            }
        }
        catch (Exception e) when (e is NotFoundUserException or NotFoundRoomException or OutOfCapacityException or OccupiedException)
        {
            _view.MyError = e.Message;
        }
    }

    /// <summary>
    /// Initialise le ViewModel de l'événement.
    /// </summary>
    public void InitializeEventViewModel()
    {
        EventViewModel eventsViewModel;
        if (IsWeekend(_view.Date))
        {
            eventsViewModel = new EventViewModel("Fermé tous les week-end", "Ouverture à partir du lundi à 8 : 00", "Aucun");
        }
        else if (IsWorkingSlot(ActualSlot()))
        {
            Event? myEvent = _myCalendar.VerifyAvailability(_idRoom, _view.Date, ActualSlot());
            string nextEventSlotFormatted = FormatNextEventSlot(myEvent);
            eventsViewModel = CreateEventViewModel(myEvent, nextEventSlotFormatted);
        }
        else
        {
            eventsViewModel = new EventViewModel("Fermé", "Ouverture à partir de 8 : 00", "Fin de journée");
        }

        UpdateViewModel(eventsViewModel);
    }

    /// <summary>
    /// Formate le créneau horaire du prochain événement.
    /// </summary>
    /// <param name="myEvent">L'événement actuel.</param>
    /// <returns>Le créneau horaire formaté.</returns>
    private string FormatNextEventSlot(Event? myEvent)
    {
        string? nextEventSlot;
        if (myEvent != null)
        {
            nextEventSlot = _myCalendar.NextOccupationSlot(myEvent.IdRoom, myEvent.Date, myEvent.Slot);
        }
        else
        {
            nextEventSlot = _myCalendar.NextOccupationSlot(_idRoom, DateOnly.FromDateTime(DateTime.Now), ActualSlot());
        }

        if (string.IsNullOrWhiteSpace(nextEventSlot))
        {
            return "Disponible pour le reste de la journée";
        }

        if (nextEventSlot.Equals("Fin de la journée"))
        {
            return "Fin de journée";
        }

        return "de " + nextEventSlot.Split(':')[0] + " à " + nextEventSlot.Split(':')[1];

        //return nextEventSlot == null ? "Disponible pour le reste de la journée" : nextEventSlot == "Fin de la journée" ? "Fin de journée" : "de " + nextEventSlot.Split(':')[0] + " à " + nextEventSlot.Split(':')[1];
    }

    /// <summary>
    /// Crée un ViewModel pour l'événement.
    /// </summary>
    /// <param name="myEvent">L'événement actuel.</param>
    /// <param name="nextEventSlotFormatted">Le créneau horaire formaté du prochain événement.</param>
    /// <returns>Le ViewModel de l'événement.</returns>
    private EventViewModel CreateEventViewModel(Event? myEvent, string nextEventSlotFormatted)
    {
        return myEvent == null
            ? new EventViewModel("Libre", "de " + ActualSlot().Start.ToString("HH:mm") + " à " + ActualSlot().End.ToString("HH:mm"), nextEventSlotFormatted)
            : new EventViewModel(myEvent.Description, "de " + ActualSlot().Start.ToString("HH:mm") + " à " + ActualSlot().End.ToString("HH:mm"), nextEventSlotFormatted);
    }

    public bool IsWorkingSlot(Slot slot)
    {
        return slot.Start.Hour >= 8 && slot.End.Hour <= 17;
    }

    /// <summary>
    /// Met à jour le ViewModel de l'événement.
    /// </summary>
    /// <param name="eventsViewModel">Le ViewModel de l'événement à mettre à jour.</param>
    private void UpdateViewModel(EventViewModel eventsViewModel)
    {
        _view.EventViewModel = eventsViewModel;
        _view.Description = eventsViewModel.Description;
        _view.Slot = ActualSlot();
        _view.Date = DateOnly.FromDateTime(DateTime.Now);
    }

    /// <summary>
    /// Vérifie si la date est un week-end.
    /// </summary>
    /// <param name="date">La date à vérifier.</param>
    /// <returns>Vrai si la date est un week-end, sinon faux.</returns>
    public bool IsWeekend(DateOnly date) => date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;

    /// <summary>
    /// Charge les ViewModels des créneaux horaires pour une date donnée.
    /// </summary>
    /// <param name="date">La date pour laquelle charger les créneaux horaires.</param>
    public void LoadTimeSlotViewModelsForDate(DateOnly date)
    {
        if (IsWeekend(date))
        {
            _view.MyError = "Impossible de réserver un week-end";
            return;
        }

        _view.MyError = string.Empty;
        var slotsAvailabilities = _myCalendar.BuildCalendar(_idRoom, date);
        _view.TimeSlotViewModels.Clear();
        foreach (var slot in slotsAvailabilities)
        {
            _view.TimeSlotViewModels.Add(new TimeSlotViewModel(slot.Key.Start.ToString(), slot.Value));
        }
    }

    /*private IEnumerable<TimeSlotViewModel> GetTimeSlotViewModelsForDate(DateTime date)
    {
        Console.WriteLine("Rechargement des créneaux pour la date : " + date);
        var slotsAvailabilities = _myCalendar.BuildCalendar(_idRoom, DateOnly.FromDateTime(date));
        return slotsAvailabilities.Select(slot => new TimeSlotViewModel(
            slot.Key.Start.ToString("HH:mm") + " - " + slot.Key.End.ToString("HH:mm"),
            slot.Value)).ToList();
    }*/

    /// <summary>
    /// Obtient le créneau horaire actuel.
    /// </summary>
    /// <returns>Le créneau horaire actuel.</returns>
    private Slot ActualSlot()
    {
        var startTime = AdaptSlot(TimeOnly.FromDateTime(DateTime.Now));
        var endTime = startTime.AddMinutes(30);
        return new Slot(startTime, endTime);
    }

    /// <summary>
    /// Adapte le créneau horaire en fonction de l'heure donnée.
    /// </summary>
    /// <param name="time">L'heure à adapter.</param>
    /// <returns>L'heure adaptée.</returns>
    private TimeOnly AdaptSlot(TimeOnly time) => time.Minute < 30 ? new TimeOnly(time.Hour, 0) : new TimeOnly(time.Hour, 30);
}
