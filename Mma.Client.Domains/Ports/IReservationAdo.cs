using Mma.Client.Domains.Entities;

namespace Mma.Client.Domains.Ports;

public interface IReservationAdo
{
    int AddReservation(Reservation reservation);

    IEnumerable<Reservation> LoadReservationsForToday(string idRoom, DateOnly date);
}
