using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Domains;

/// <summary>
/// This class is responsible for validating the capacity of a room.
/// </summary>
public class CapacityValidator
{
    private readonly IUserAndRoomAdo<Room> _rooms;

    /// <summary>
    /// Initializes a new instance of the <see cref="CapacityValidator"/> class.
    /// </summary>
    /// <param name="rooms">The list of all rooms.</param>
    public CapacityValidator(IUserAndRoomAdo<Room> rooms)
    {
        _rooms = rooms;
    }

    /// <summary>
    /// This method checks if the capacity of a room is sufficient for the number of people.
    /// </summary>
    /// <param name="idRoom">The room's id.</param>
    /// <param name="nbPersonnes">The number of people.</param>
    /// <returns>Returns true if the room's capacity is sufficient, false otherwise.</returns>
    public bool IsCapacitySufficient(string idRoom, int nbPersonnes)
    {
        var room = _rooms.GetById(idRoom);
        return room?.Capacity >= nbPersonnes;
    }
}
