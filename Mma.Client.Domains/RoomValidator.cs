using Mma.Client.Domains.Services;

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
