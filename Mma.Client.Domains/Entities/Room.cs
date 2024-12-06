namespace Mma.Client.Domains.entities;

/// <summary>
/// This record represents a room in the system
/// </summary>
/// <param name="IdRoom">The room's id.</param>
/// <param name="Name">The room's name</param>
/// <param name="Capacity">The room's capacity.</param>
public record Room(string IdRoom, string Name, int Capacity){};
