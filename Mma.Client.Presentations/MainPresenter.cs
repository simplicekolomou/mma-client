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
    private IReservationRequest _reservationRequest;
    private static readonly ILogger Logger = Log.ForContext<MainPresenter>();

    public MainPresenter(IMainView view, IMyCalendar myCalendar, IAllRooms allRooms, IReservationRequest request, string idRoom)
    {
        _view = view;
        _myCalendar = myCalendar;
        _allRooms = allRooms;
        _reservationRequest = request;
        _idRoom = idRoom;
    }

    public void Launch()
    {
        //abonnement aux evenements
        _view.LoadCalendar += (sender, eventArgs)=>LoadCalendar(_idRoom, _view.Date);
        _view.LoadActualEvent += (sender, eventArgs)=>LoadActualEvent(_idRoom, _view.Date, ActualSlot());
        //initialisation des valeurs
        var room = _allRooms.GetRoomById(_idRoom);
        var roomViewModel = new RoomViewModel(room.IdRoom, room.Name);

        _view.RoomViewModel = roomViewModel;
        var myEvent = _myCalendar.VerifyAvailability(_idRoom, _view.Date, ActualSlot());
        var eventsViewModel = new EventViewModel(myEvent?.Description ?? "Libre", ActualSlot().ToString());
        _view.EventViewModel = eventsViewModel;
        Console.WriteLine("Affichage de l'event : " +_view.EventViewModel.Description);
        _view.Description = eventsViewModel.Description;
        _view.Slot = ActualSlot();
        _view.Date = DateOnly.FromDateTime(DateTime.Now);
        _view.Slot = ActualSlot();
    }

    public void LoadCalendar(string idRoom, DateOnly date)
    {
        Console.WriteLine("LoadCalendar");
        var todaysOccupationViewModel = new TodaysOccupationViewModel(idRoom, _myCalendar.BuildCalendar);
        todaysOccupationViewModel.SelectedDate = date;
        _view.TodaysOccupations = new List<TodaysOccupationViewModel> { todaysOccupationViewModel };
    }

    public void LoadActualEvent(string idRoom, DateOnly date, Slot slot)
    {
        Console.WriteLine("LoadActualEvent");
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
                _view.ActualRoomOccupation = new ActualRoomOccupationViewModel(room, currentEvent, "Libre", currentEvent.Date);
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
                _view.ActualRoomOccupation = new ActualRoomOccupationViewModel(room, null, "Libre", date);
            }
        }
    }

    private Slot ActualSlot()
    {
        var startTime = AdaptSlot(TimeOnly.FromDateTime(DateTime.Now));
        var endTime = startTime.AddMinutes(30);
        return new Slot(startTime, endTime);
    }

    private TimeOnly AdaptSlot(TimeOnly time) => time.Minute < 30 ? new TimeOnly(time.Hour, 0) : new TimeOnly(time.Hour, 30);
}
