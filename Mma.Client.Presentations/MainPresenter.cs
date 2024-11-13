using Mma.Client.Domains;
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
        //_view.SlotViewModels = new List<SlotViewModel>();
    }

    public void Launch()
    {
        //abonnement aux evenements
        _view.LoadCalendar += (sender, eventArgs)=>LoadCalendar(_idRoom, _view.Date);
        _view.LoadActualEvent += (sender, eventArgs)=>LoadActualEvent(_idRoom, _view.Date, ActualSlot());
        //initialisation des valeurs
        var room = _allRooms.GetRoomById(_idRoom);
        var slots = _workingDaySlot.GenerateSlots().ToList();
        /*foreach (var slot in slots)
        {

            _view.SlotViewModels.Add(new SlotViewModel(slot.Start.ToString("HH:mm")));
        }*/
        var slotsAvailabilities = _myCalendar.BuildCalendar(_idRoom, _view.Date).ToList();
        foreach (var slot in slots)
        {
            if (slotsAvailabilities.Any(sa => sa.Key == slot))
            {
                _view.TimeSlotViewModels.Add(new TimeSlotViewModel(slot.Start.ToString(), Availability.Occupied));
            }
            else
            {
                _view.TimeSlotViewModels.Add(new TimeSlotViewModel(slot.ToString(), Availability.Available));
            }
        }
        /*foreach (var timeSlotViewModel in _view.TimeSlotViewModels)
        {
            // Accédez aux propriétés de timeSlotViewModel ici
            Console.WriteLine(timeSlotViewModel.Slot);
            Console.WriteLine(timeSlotViewModel.Availability);
        }*/
        _view.RoomViewModel = new RoomViewModel(room.IdRoom, room.Name);
        var myEvent = _myCalendar.VerifyAvailability(_idRoom, _view.Date, ActualSlot());
        var nextEventSlot = _myCalendar.NextOccupationSlot(myEvent?.IdRoom??_idRoom, myEvent?.Date ?? DateOnly.FromDateTime(DateTime.Now), myEvent?.Slot ?? ActualSlot());
        var eventsViewModel = new EventViewModel(
            myEvent?.Description ?? "Libre",
            "de " + ActualSlot().Start.ToString("HH:mm") + " à " + ActualSlot().End.ToString("HH:mm"),
            nextEventSlot != null ? "de " + nextEventSlot.Start.ToString("HH:mm") + " à " + nextEventSlot.End.ToString("HH:mm") : "Libre pour le reste de la journée"
        );
        _view.EventViewModel = eventsViewModel;
        _view.Description = eventsViewModel.Description;
        _view.Slot = ActualSlot();
        _view.Date = DateOnly.FromDateTime(DateTime.Now);
        _view.Slot = ActualSlot();
    }

    public void LoadCalendar(string idRoom, DateOnly date)
    {

    }

    public void LoadActualEvent(string idRoom, DateOnly date, Slot slot)
    {
        /*Console.WriteLine("LoadActualEvent");
        var room = _allRooms.GetRoomById(idRoom);
        var currentEvent = _myCalendar.VerifyAvailability(idRoom, date, slot);
        if (currentEvent != null)
        {
            var nextEventSlot = _myCalendar.NextOccupationSlot(idRoom, date, currentEvent.Slot);
            if (nextEventSlot != null)
            {
                _view.ActualRoomOccupation = new ActualRoomOccupationViewModel(room, currentEvent, nextEventSlot, currentEvent.Date);
            }else
            {
                _view.ActualRoomOccupation = new ActualRoomOccupationViewModel(room, currentEvent, null, currentEvent.Date);
            }
        }
        else
        {
            var nextEventSlot = _myCalendar.NextOccupationSlot(idRoom, date, slot);
            if (nextEventSlot != null)
            {
                _view.ActualRoomOccupation = new ActualRoomOccupationViewModel(room, null, nextEventSlot, date);
            }else
            {
                Console.WriteLine(_view);
                _view.ActualRoomOccupation = new ActualRoomOccupationViewModel(room, null, null, date);
            }
        }*/
    }

    private Slot ActualSlot()
    {
        var startTime = AdaptSlot(TimeOnly.FromDateTime(DateTime.Now));
        var endTime = startTime.AddMinutes(30);
        return new Slot(startTime, endTime);
    }

    private TimeOnly AdaptSlot(TimeOnly time) => time.Minute < 30 ? new TimeOnly(time.Hour, 0) : new TimeOnly(time.Hour, 30);
}
