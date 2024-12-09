using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Domains;

/// <summary>
/// This class represents a list of rooms in the system.
/// </summary>
public class AllRooms : IAllRooms
{
    private readonly IEnumerable<Room> _rooms;
    
    public AllRooms(IUserAndRoomAdo<Room> repository)
    {
        _rooms = repository.GetAll();
    }

    public IEnumerable<Room> GetRooms()
    {
        return _rooms;
    }

    public Room? GetRoomById(string id)
    {
        return _rooms.FirstOrDefault(r => r.IdRoom == id);
    }
}
