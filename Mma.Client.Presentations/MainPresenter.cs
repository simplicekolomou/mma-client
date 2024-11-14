using Mma.Client.Domains;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Exceptions;
using Mma.Client.Domains.Services;
using Mma.Client.Presentations.ViewModels;
using Serilog;

namespace Mma.Client.Presentations;

public class MainPresenter
{
    private readonly IMainView _view;
    private readonly string _idRoom;
    private readonly IMyCalendar _myCalendar;
    private readonly IAllRooms _allRooms;
    private readonly IWorkingDaySlot _workingDaySlot;
    private IReservationRequest _reservationRequest;
    private static readonly ILogger Logger = Log.ForContext<MainPresenter>();

    public MainPresenter(IMainView view, IMyCalendar myCalendar, IAllRooms allRooms, IReservationRequest request, IWorkingDaySlot workingDaySlot, string idRoom)
    {
        _view = view;
        _myCalendar = myCalendar;
        _allRooms = allRooms;
        _reservationRequest = request;
        _workingDaySlot = workingDaySlot;
        _idRoom = idRoom;
        _view.TimeSlotViewModels = new List<TimeSlotViewModel>();
        _view.AddReservation += OnAddEvent;
        _view.DateForTimeSlotViewModelsChanged += OnDateForTimeSlotViewModelsChanged;
    }

    public void Launch()
    {
        InitializeRoomViewModel();
        InitializeEventViewModel();
        IntializeTimeSlotViewModels();
        LoadTimeSlotViewModelsForDate(_view.Date);
    }

    private void InitializeRoomViewModel()
    {
        Room room = _allRooms.GetRoomById(_idRoom);
        if (room == null)
        {
            Logger.Error("Room with ID {RoomId} does not exist.", _idRoom);
            throw new RoomNotFoundException($"Room with ID {_idRoom} does not exist.");
        }
        var slots = _workingDaySlot.GenerateSlots().ToList();
        var slotsAvailabilities = _myCalendar.BuildCalendar(_idRoom, _view.Date);
        _view.RoomViewModel = new RoomViewModel(room.IdRoom, room.Name);
    }

    public void IntializeTimeSlotViewModels()
    {
        if(IsWeekend(_view.Date))
        {
            _view.MyError = "Impossible de réserver un week-end";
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

    public void OnDateForTimeSlotViewModelsChanged(object sender, EventArgs e)
    {
        LoadTimeSlotViewModelsForDate(_view.Date);
    }

    public void OnAddEvent(object sender, EventArgs e)
    {
        if(IsWeekend(_view.ReservationDate))
        {
            _view.MyError = "Impossible de réserver un week-end";
            return;
        }

        _view.MyError = string.Empty;
        Reservation reservation = new Reservation(_view.IdRoom, _view.Matricule, _view.Date, _view.Slot, _view.Description, _view.NbPerson);
        ProcessReservation(reservation);
        ClearView();
    }

    private void ClearView()
    {
        _view.Description = string.Empty;
        _view.NbPerson = 1;
        _view.Matricule = string.Empty;
    }

    private void ProcessReservation(Reservation reservation)
    {
        try
        {
            if (_reservationRequest.IsValidReservation(reservation))
            {
                _reservationRequest.AddReservation(reservation);
            }
            else
            {
                Logger.Information("La reservation est invalide!");
            }
        }catch (Exception e) when (e is NotFoundUserException or NotFoundRoomException or OutOfCapacityException or OccupiedException)
        {
            _view.MyError = e.Message;
            Logger.Error(e.Message);
        }
    }

    private void InitializeEventViewModel()
    {
        Event? myEvent = _myCalendar.VerifyAvailability(_idRoom, _view.Date, ActualSlot());
        Slot nextEventSlot = _myCalendar.NextOccupationSlot(myEvent?.IdRoom ?? _idRoom, myEvent?.Date ?? DateOnly.FromDateTime(DateTime.Now), myEvent?.Slot ?? ActualSlot());
        var nextEventSlotString = nextEventSlot == null ? "Disponible pour le reste de la journée" : "de " + nextEventSlot?.Start.ToString("HH:mm") + " à " + nextEventSlot?.End.ToString("HH:mm");
        var eventsViewModel = new EventViewModel(
            myEvent?.Description ?? "Disponible",
            "de " + ActualSlot().Start.ToString("HH:mm") + " à " + ActualSlot().End.ToString("HH:mm"), nextEventSlotString
            );
        _view.EventViewModel = eventsViewModel;
        _view.Description = eventsViewModel.Description;
        _view.Slot = ActualSlot();
        _view.Date = DateOnly.FromDateTime(DateTime.Now);
        _view.Slot = ActualSlot();
    }

    public bool IsWeekend(DateOnly date)
    {
        Console.WriteLine("La date selectionnée est : " + date);
        return date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
    }

    public void LoadTimeSlotViewModelsForDate(DateOnly date)
    {
        if (IsWeekend(date))
        {
            _view.MyError = "Impossible de réserver un week-end";
            return;
        }
        _view.MyError = "";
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

    private Slot ActualSlot()
    {
        var startTime = AdaptSlot(TimeOnly.FromDateTime(DateTime.Now));
        var endTime = startTime.AddMinutes(30);
        return new Slot(startTime, endTime);
    }

    private TimeOnly AdaptSlot(TimeOnly time) => time.Minute < 30 ? new TimeOnly(time.Hour, 0) : new TimeOnly(time.Hour, 30);
}
