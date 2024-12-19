using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Presentations;
public class MainPresenterServices
{
    private readonly IUserAndRoomAdo<Room> _rooms;
    private readonly IReservationManager _reservationManager;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainPresenterServices"/> class.
    /// </summary>
    /// <param name="rooms">The list of rooms.</param>
    /// <param name="reservationManager">The reservation manager.</param>
    public MainPresenterServices(IUserAndRoomAdo<Room> rooms, IReservationManager reservationManager)
    {
        _rooms = rooms;
        _reservationManager = reservationManager;
    }

    public void ProcessReservation()
    {
        _reservationManager.ProcessReservation();
    }

    public Room? GetRoomById(string idRoom)
    {
        return _rooms.GetById(idRoom);
    }
}
