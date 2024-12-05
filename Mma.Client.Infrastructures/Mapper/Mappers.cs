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
    private readonly IUserAndRoomAdo<User> _users;

    public Mappers(IUserAndRoomAdo<User> users)
    {
        _users = users;
    }

    /// <summary>
    /// Convertit un objet Event en un objet ReservationInfos.
    /// </summary>
    /// <param name="reservation">L'objet Event à convertir.</param>
    /// <returns>L'objet ReservationInfos converti.</returns>
    public ReservationInfos EventToReservation(Reservation reservation)
    {
        var user = _users.GetById(reservation.Matricule);
        return new ReservationInfos(
            reservation.IdRoom,
            new User(reservation.Matricule, user!.Name, user!.Email),
            reservation.Description,
            reservation.Date,
            new Slot(reservation.Slot.Start, reservation.Slot.End));
    }
}
