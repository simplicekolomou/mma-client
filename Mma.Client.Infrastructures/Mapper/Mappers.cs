using Mma.Client.Domains;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Infrastructures.mapper;

/// <summary>
/// Classe Mappers pour convertir les objets Reservation en Event et vice versa.
/// </summary>
public class Mappers : IEventDto
{
    private readonly IAllUsers _allUsers;

    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="Mappers"/>.
    /// </summary>
    /// <param name="allUsers">La liste des utilisateurs du système.</param>
    public Mappers(IAllUsers allUsers)
    {
        _allUsers = allUsers;
    }

    /// <summary>
    /// Convertit un objet Reservation en un objet Event.
    /// </summary>
    /// <param name="reservation">L'objet Reservation à convertir.</param>
    /// <returns>L'objet Event converti.</returns>
    public Event ReservationToEvent(Reservation reservation)
    {
        User user = _allUsers.GetUserByMatricule(reservation.Matricule)!;
        return new Event(
            reservation.IdRoom,
            reservation.Date,
            new Slot(reservation.Slot.Start, reservation.Slot.End),
            reservation.Description,
            user);
    }

    /// <summary>
    /// Convertit un objet Event en un objet ReservationInfos.
    /// </summary>
    /// <param name="eventToConvert">L'objet Event à convertir.</param>
    /// <returns>L'objet ReservationInfos converti.</returns>
    public ReservationInfos EventToReservation(Event eventToConvert)
    {
        return new ReservationInfos(
            eventToConvert.IdRoom,
            new User(eventToConvert.User.Matricule, eventToConvert.User.Name, eventToConvert.User.Email),
            eventToConvert.Description,
            eventToConvert.Date,
            new Slot(eventToConvert.Slot.Start, eventToConvert.Slot.End));
    }
}
