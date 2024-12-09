using Mma.Client.Domains.entities;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Domains;

/// <summary>
/// This class is responsible for validating the room.
/// </summary>
public class RoomValidator
{
    private readonly IUserAndRoomAdo<Room> _rooms;

    /// <summary>
    /// Initializes a new instance of the <see cref="RoomValidator"/> class.
    /// </summary>
    /// Constructor.
    /// <param name="rooms">The room ado.</param>
    public RoomValidator(IUserAndRoomAdo<Room> rooms)
    {
        _rooms = rooms;
    }

    /// <summary>
    /// This method is responsible for validating the room.
    /// </summary>
    /// <param name="reservation">The reservation for which the room is validated.</param>
    /// <returns>Returns true if the room exists, false otherwise.</returns>
    public bool IsExistingRoom(Reservation reservation)
    {
        return _rooms.GetAll().Any(room => room.IdRoom.Equals(reservation.IdRoom));
    }
}
