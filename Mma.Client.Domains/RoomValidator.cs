using Mma.Client.Domains.entities;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Domains;

public class RoomValidator
{
    private readonly IUserAndRoomAdo<Room> _rooms;

    public RoomValidator(IUserAndRoomAdo<Room> rooms)
    {
        _rooms = rooms;
    }

    public bool IsExistingRoom(Reservation reservation)
    {
        return _rooms.GetAll().Any(room => room.IdRoom.Equals(reservation.IdRoom));
    }
}
