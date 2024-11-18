using Mma.Client.Domains.entities;

namespace Mma.Client.Domains;

/// <summary>
/// Représente les informations d'une réservation avec les détails de la salle, de l'utilisateur, de la description, de la date et du créneau horaire.
/// </summary>
/// <param name="IdRoom">L'ID de la salle.</param>
/// <param name="User">L'utilisateur qui a fait la réservation.</param>
/// <param name="Description">La description de la réservation.</param>
/// <param name="Date">La date de la réservation.</param>
/// <param name="Slot">Le créneau horaire de la réservation.</param>
public record ReservationInfos(string IdRoom, User User, string Description, DateOnly Date, Slot Slot);
