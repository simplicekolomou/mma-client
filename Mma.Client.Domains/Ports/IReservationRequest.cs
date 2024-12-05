using Mma.Client.Domains.Entities;

namespace Mma.Client.Domains.Ports;

public interface IReservationRequest
{
    bool IsValidReservation(Reservation reservation);

    void AddReservation(Reservation reservation, ISet<int> services);
}
