using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Domains;

public class RoomValidator
{
    private readonly IAllRooms _allRooms;

    public RoomValidator(IAllRooms allRooms)
    {
        _allRooms = allRooms;
    }

    public bool IsExistingRoom(Reservation reservation)
    {
        return _allRooms.GetRooms().Any(room => room.IdRoom.Equals(reservation.IdRoom));
    }
}
