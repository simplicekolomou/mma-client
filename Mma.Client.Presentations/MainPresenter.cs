using Mma.Client.Domains.Ports;
using Mma.Client.Presentations.Exceptions;
using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations;

/// <summary>
/// This class is the main presenter of the application.
/// It is responsible for managing the main view of the application.
/// </summary>
public class MainPresenter
{
    private readonly MainPresenterServices _mainPresenterServices;
    private readonly IMyCalendar _myCalendar;
    private readonly EventViewModelManager _eventViewModelManager;
    private readonly ServicesManager _servicesManager;
    private readonly IMainView _view;
    private readonly string _idRoom;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainPresenter"/> class.
    /// </summary>
    /// <param name="myCalendar">The calendar.</param>
    /// <param name="services">The services of the main presenter.</param>
    /// <param name="serviceAdo">The service's ado.</param>
    /// <param name="view">The main view.</param>
    /// <param name="idRoom">The id of room.</param>
    /// <param name="reservationManager">The reservation manager.</param>
    public MainPresenter(IMyCalendar myCalendar, MainPresenterServices services, IServiceAdo serviceAdo, IMainView view, string idRoom, IReservationManager reservationManager)
    {
        _idRoom = idRoom;
        _view = view;
        _mainPresenterServices = services;
        _myCalendar = myCalendar;
        _eventViewModelManager = new EventViewModelManager(myCalendar, reservationManager, _view, _idRoom);
        _view.TimeSlotViewModels = new List<TimeSlotViewModel>();
        _view.AddReservation += (sender, args) => OnAddEvent();
        _view.Services = new List<ServiceViewModel>();
        _servicesManager = new ServicesManager(serviceAdo);
        _view.DateForTimeSlotViewModelsChanged += (sender, args) => OnDateForTimeSlotViewModelsChanged();
    }

    /// <summary>
    /// This method launches the main presenter.
    /// </summary>
    public void Launch()
    {
        InitializeRoomViewModel();
        _eventViewModelManager.InitializeEventViewModel();
        LoadTimeSlotViewModelsForDate(_view.Date);
        var services = _servicesManager.LoadServices();
        foreach (var service in services)
        {
            _view.Services.Add(new ServiceViewModel(service.Key, service.Value));
        }
    }

    /// <summary>
    /// This method initializes the room view model.
    /// </summary>
    /// <exception cref="RoomNotFoundException">The exception to launch when the room cannot be found.</exception>
    public void InitializeRoomViewModel()
    {
        var room = _mainPresenterServices.GetRoomById(_idRoom);
        if (room == null)
        {
            throw new RoomNotFoundException($"Room with ID {_idRoom} does not exist.");
        }

        _view.RoomViewModel = new RoomViewModel(room.IdRoom, room.Name);
    }

    /// <summary>
    /// This method is called when the date for the time slot view models has changed.
    /// </summary>
    public void OnDateForTimeSlotViewModelsChanged()
    {
        LoadTimeSlotViewModelsForDate(_view.Date);
    }

    /// <summary>
    /// This method is called when the user wants to add an event.
    /// It's responsible for processing the reservation and clean the view.
    /// </summary>
    public void OnAddEvent()
    {
        _mainPresenterServices.ProcessReservation();
        ClearView();
    }

    private void ClearView()
    {
        _view.ReservationDescription = string.Empty;
        _view.NbPerson = 1;
        _view.Matricule = string.Empty;
    }

    /// <summary>
    /// This method loads the time slot view models for a given date.
    /// </summary>
    /// <param name="date">The date of time slot.</param>
    public void LoadTimeSlotViewModelsForDate(DateOnly date)
    {
        _view.MyError = string.Empty;
        var slotsAvailabilities = _myCalendar.BuildCalendar(_idRoom, date);
        _view.TimeSlotViewModels.Clear();
        foreach (var slot in slotsAvailabilities)
        {
            _view.TimeSlotViewModels.Add(new TimeSlotViewModel(slot.Key.Start.ToString(), slot.Value));
        }
    }
}
