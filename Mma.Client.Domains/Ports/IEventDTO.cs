using Mma.Client.Domains.entities;

namespace Mma.Client.Domains.Services;

public interface IEventDto
{
    Event ReservationToEvent(Reservation reservation);

    ReservationInfos EventToReservation(Event eventToConvert);
}
