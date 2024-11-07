namespace Mma.Client.Domains.entities;

public record Event(string IdRoom, DateOnly Date, Slot Slot, string Description, User User);
