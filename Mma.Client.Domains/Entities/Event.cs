namespace Mma.Client.Domains.entities;
/// <summary>
/// Represents an event with details about the room, date, time slot, description, and user.
/// </summary>
/// <param name="IdRoom">The ID of the room where the event is held.</param>
/// <param name="Date">The date of the event.</param>
/// <param name="Slot">The time slot of the event.</param>
/// <param name="Description">A description of the event.</param>
/// <param name="User">The user associated with the event.</param>
public record Event(string IdRoom, DateOnly Date, Slot Slot, string Description, User User);
