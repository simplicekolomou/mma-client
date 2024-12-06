using Mma.Client.Domains.entities;

namespace Mma.Client.Domains.Ports;

/// <summary>
/// This interface is used to get all rooms and get a room by id.
/// </summary>
public interface IAllRooms
{
    /// <summary>
    /// This method is used to get all rooms.
    /// </summary>
    /// <returns>Return the list of all rooms or empty list if no room found.</returns>
    IEnumerable<Room> GetRooms();

    /// <summary>
    /// This method is used to get a room by id.
    /// </summary>
    /// <param name="idRoom">The id room.</param>
    /// <returns>A room if found, null otherwise.</returns>
    Room? GetRoomById(string idRoom);
}
