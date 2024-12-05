using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Domains;

public class CapacityValidator
{
    private readonly IUserAndRoomAdo<Room> _rooms;

    public CapacityValidator(IUserAndRoomAdo<Room> rooms)
    {
        _rooms = rooms;
    }

    public bool IsCapacitySufficient(string idRoom, int nbPersonnes)
    {
        var room = _rooms.GetById(idRoom);
        return room?.Capacity >= nbPersonnes;
    }
}
