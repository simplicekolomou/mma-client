using Mma.Client.Domains.entities;

namespace Mma.Client.Domains.Services;

public interface IAllRooms
{
    IEnumerable<Room> GetRooms();

    Room? GetRoomById(string idRoom);
}
