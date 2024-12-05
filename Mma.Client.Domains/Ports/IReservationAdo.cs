using Mma.Client.Domains.Entities;

namespace Mma.Client.Domains.Ports;

public interface IReservationAdo
{
    long AddREservation(Reservation reservation);

    IEnumerable<Reservation> LoadReservationsForToday(string idRoom, DateOnly date);
}
