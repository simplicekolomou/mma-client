namespace Mma.Client.Domains.Entities;

/// <summary>
/// This record represents a reservation.
/// </summary>
/// <param name="IdRoom">The room's id.</param>
/// <param name="Matricule">The user's id</param>
/// <param name="Date">The date of reservation.</param>
/// <param name="Slot">The of reservation.</param>
/// <param name="Description">The description of reservation.</param>
/// <param name="NbParticipants">The number of people.</param>
public record Reservation(string IdRoom, string Matricule, DateOnly Date, Slot Slot, string Description, int NbParticipants)
{}
