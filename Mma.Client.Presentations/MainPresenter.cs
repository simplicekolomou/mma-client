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
    private readonly TimeSlotManager _timeSlotManager;
    private readonly EventViewModelManager _eventViewModelManager;
    private readonly ServicesManager _servicesManager;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainPresenter"/> class.
    /// </summary>
    /// <param name="myCalendar">The calendar.</param>
    /// <param name="services">The services of the main presenter.</param>
    /// <param name="serviceAdo">The service's ado.</param>
    public MainPresenter(IMyCalendar myCalendar, MainPresenterServices services, IServiceAdo serviceAdo)
    {
        _mainPresenterServices = services;
        _timeSlotManager = new TimeSlotManager(myCalendar, _mainPresenterServices.View, _mainPresenterServices.IdRoom);
        _eventViewModelManager = new EventViewModelManager(myCalendar, _mainPresenterServices);
        _mainPresenterServices.View.TimeSlotViewModels = new List<TimeSlotViewModel>();
        _mainPresenterServices.View.AddReservation += (sender, args) => OnAddEvent();
        _mainPresenterServices.View.Services = new List<ServiceViewModel>();
        _servicesManager = new ServicesManager(serviceAdo);
        _mainPresenterServices.View.DateForTimeSlotViewModelsChanged += (sender, args) => OnDateForTimeSlotViewModelsChanged();
    }

    /// <summary>
    /// This method launches the main presenter.
    /// </summary>
    public void Launch()
    {
        InitializeRoomViewModel();
        _eventViewModelManager.InitializeEventViewModel();
        _timeSlotManager.LoadTimeSlotViewModelsForDate(_mainPresenterServices.View.Date);
        var services = _servicesManager.LoadServices();
        foreach (var service in services)
        {
            _mainPresenterServices.View.Services.Add(new ServiceViewModel(service.Key, service.Value));
        }
    }

    /// <summary>
    /// This method initializes the room view model.
    /// </summary>
    /// <exception cref="RoomNotFoundException">The exception to launch when the room cannot be found.</exception>
    public void InitializeRoomViewModel()
    {
        var room = _mainPresenterServices.Rooms.GetById(_mainPresenterServices.IdRoom);
        if (room == null)
        {
            throw new RoomNotFoundException($"Room with ID {_mainPresenterServices.IdRoom} does not exist.");
        }

        _mainPresenterServices.View.RoomViewModel = new RoomViewModel(room.IdRoom, room.Name);
    }

    /// <summary>
    /// This method is called when the date for the time slot view models has changed.
    /// </summary>
    public void OnDateForTimeSlotViewModelsChanged()
    {
        _timeSlotManager.LoadTimeSlotViewModelsForDate(_mainPresenterServices.View.Date);
    }

    /// <summary>
    /// This method is called when the user wants to add an event.
    /// It's responsible for processing the reservation and clean the view.
    /// </summary>
    public void OnAddEvent()
    {
        _mainPresenterServices.ReservationManager.ProcessReservation();

        ClearView();
    }

    private void ClearView()
    {
        _mainPresenterServices.View.ReservationDescription = string.Empty;
        _mainPresenterServices.View.NbPerson = 1;
        _mainPresenterServices.View.Matricule = string.Empty;
    }
}
