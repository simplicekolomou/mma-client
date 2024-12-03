using Mma.Client.Domains.Services;
using Mma.Client.Presentations.Exceptions;
using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations;

/// <summary>
/// Classe principale pour gérer les présentations.
/// </summary>
public class MainPresenter
{
    private readonly MainPresenterServices _mainPresenterServices;
    private readonly TimeSlotManager _timeSlotManager;
    private readonly EventViewModelManager _eventViewModelManager;

    public MainPresenter(IMyCalendar myCalendar, MainPresenterServices services)
    {
        _mainPresenterServices = services;
        _timeSlotManager = new TimeSlotManager(myCalendar, _mainPresenterServices.View, _mainPresenterServices.IdRoom);
        _eventViewModelManager = new EventViewModelManager(myCalendar, _mainPresenterServices);
        _mainPresenterServices.View.TimeSlotViewModels = new List<TimeSlotViewModel>();
        _mainPresenterServices.View.AddReservation += (sender, args) => OnAddEvent();
        _mainPresenterServices.View.DateForTimeSlotViewModelsChanged += (sender, args) => OnDateForTimeSlotViewModelsChanged();
    }

    public void Launch()
    {
        InitializeRoomViewModel();
        _eventViewModelManager.InitializeEventViewModel();
        _timeSlotManager.LoadTimeSlotViewModelsForDate(_mainPresenterServices.View.Date);
    }

    public void InitializeRoomViewModel()
    {
        var room = _mainPresenterServices.AllRooms.GetRoomById(_mainPresenterServices.IdRoom);
        if (room == null)
        {
            throw new RoomNotFoundException($"Room with ID {_mainPresenterServices.IdRoom} does not exist.");
        }

        _mainPresenterServices.View.RoomViewModel = new RoomViewModel(room.IdRoom, room.Name);
    }

    public void OnDateForTimeSlotViewModelsChanged()
    {
        _timeSlotManager.LoadTimeSlotViewModelsForDate(_mainPresenterServices.View.Date);
    }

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
