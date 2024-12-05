namespace Mma.Client.Domains.Entities;

/// <summary>
/// Représente une réservation avec les détails de la salle, de l'utilisateur, de la date, du créneau horaire, de la description et du nombre de participants.
/// </summary>
/// <param name="IdRoom">L'ID de la salle.</param>
/// <param name="Matricule">Le matricule de l'utilisateur.</param>
/// <param name="Date">La date de la réservation.</param>
/// <param name="Slot">Le créneau horaire de la réservation.</param>
/// <param name="Description">La description de la réservation.</param>
/// <param name="NbParticipants">Le nombre de participants à la réservation.</param>
public record Reservation(string IdRoom, string Matricule, DateOnly Date, Slot Slot, string Description, int NbParticipants)
{}
