using Mma.Client.Domains;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Services;

namespace Mma.Client.Infrastructures.mapper;

public class Mappers : IEventDto
{
    private readonly IAllUsers _allUsers;
    private readonly IAllRooms _allRooms;

    public Mappers(IAllUsers allUsers, IAllRooms allRooms)
    {
        _allUsers = allUsers;
        _allRooms = allRooms;
    }

    public Event ReservationToEvent(Reservation reservation)
    {
        User user = _allUsers.GetUserByMatricule(reservation.Matricule);
        return new Event(
            reservation.IdRoom,
            reservation.Date,
            new Slot(reservation.Slot.Start, reservation.Slot.End),
            reservation.Description,
            user);
    }

    public ReservationInfos EventToReservation(Event eventToConvert)
    {
        var room = _allRooms.GetRoomById(eventToConvert.IdRoom);
        return new ReservationInfos(
            eventToConvert.IdRoom,
            room.Capacity,
            eventToConvert.User.Name,
            eventToConvert.User.Matricule,
            eventToConvert.User.Email,
            eventToConvert.Description,
            eventToConvert.Date,
            new Slot(eventToConvert.Slot.Start, eventToConvert.Slot.End));
    }
}
