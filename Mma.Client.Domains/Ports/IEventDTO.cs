using Mma.Client.Domains.entities;
using Mma.Client.Domains.Entities;

namespace Mma.Client.Domains.Ports;

public interface IEventDto
{
    ReservationInfos EventToReservation(Reservation reservation);
}
