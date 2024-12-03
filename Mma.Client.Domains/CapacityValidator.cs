using Mma.Client.Domains.Services;

namespace Mma.Client.Domains;

public class CapacityValidator
{
    private readonly IAllRooms _allRooms;

    public CapacityValidator(IAllRooms allRooms)
    {
        _allRooms = allRooms;
    }

    public bool IsCapacitySufficient(string idRoom, int nbPersonnes)
    {
        var room = _allRooms.GetRoomById(idRoom);
        return room?.Capacity >= nbPersonnes;
    }
}
