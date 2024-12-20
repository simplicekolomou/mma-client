using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Presentations;
public class MainPresenterServices
{
    private readonly IUserAndRoomAdo<Room> _rooms;
    private readonly IReservationManager _reservationManager;
    private readonly EventViewModelManager _eventViewModelManager;
    private readonly ServicesManager _servicesManager;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainPresenterServices"/> class.
    /// </summary>
    /// <param name="rooms">The list of rooms.</param>
    /// <param name="reservationManager">The reservation manager.</param>
    /// <param name="eventViewModelManager">The event view model manager.</param>
    /// <param name="serviceAdo">The service's ado.</param>
    public MainPresenterServices(IUserAndRoomAdo<Room> rooms, IReservationManager reservationManager, EventViewModelManager eventViewModelManager, IServiceAdo serviceAdo)
    {
        _rooms = rooms;
        _reservationManager = reservationManager;
        _eventViewModelManager = eventViewModelManager;
        _servicesManager = new ServicesManager(serviceAdo);
    }

    /// <summary>
    /// This method processes the reservation.
    /// </summary>
    public void ProcessReservation() => _reservationManager.ProcessReservation();

    /// <summary>
    /// This method gets the room by its id.
    /// </summary>
    /// <param name="idRoom">The id of room.</param>
    /// <returns>Returns a room if it's found, null otherwise.</returns>
    public Room? GetRoomById(string idRoom) => _rooms.GetById(idRoom);

    /// <summary>
    /// This method initializes the event view model.
    /// </summary>
    public void InitializeEventViewModel() => _eventViewModelManager.InitializeEventViewModel();

    /// <summary>
    /// This method loads the services.
    /// </summary>
    /// <returns>Returns the list of services.</returns>
    public IDictionary<int, string> LoadServices() => _servicesManager.LoadServices();
}
