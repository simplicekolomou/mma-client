namespace Mma.Client.Domains;

public record Reservation(string IdRoom, string Matricule, DateOnly Date, Slot Slot, string Description, int NbParticipants)
{}
