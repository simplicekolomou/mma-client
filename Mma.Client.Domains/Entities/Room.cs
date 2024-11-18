namespace Mma.Client.Domains.entities;

/// <summary>
/// Represents a room with an ID, name, and capacity.
/// </summary>
/// <param name="IdRoom">The unique identifier for the room.</param>
/// <param name="Name">The name of the room.</param>
/// <param name="Capacity">The capacity of the room.</param>
public record Room(string IdRoom, string Name, int Capacity){};
