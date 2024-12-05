using Mma.Client.Domains.entities;
using Mma.Client.Domains.Entities;

namespace Mma.Client.Domains.Ports;

public interface IEventDto
{
    Event ReservationToEvent(Reservation reservation);

    ReservationInfos EventToReservation(Event eventToConvert);
}
