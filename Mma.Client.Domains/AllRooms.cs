using Mma.Client.Domains.entities;
using Mma.Client.Domains.Services;

namespace Mma.Client.Domains;

public class AllRooms : IAllRooms
{
    private readonly IEnumerable<Room> _rooms;
    private readonly ICsvRepository<Room> _repository;

    public AllRooms(ICsvRepository<Room> repository)
    {
        _repository = repository;
        _rooms = _repository.Load();
    }

    public IEnumerable<Room> GetRooms()
    {
        return _rooms;
    }

    public Room GetRoomById(string id)
    {
        return _rooms.FirstOrDefault(r => r.IdRoom == id)!;
    }
}
