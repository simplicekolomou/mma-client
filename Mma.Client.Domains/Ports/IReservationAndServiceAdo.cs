namespace Mma.Client.Domains.Ports;

public interface IReservationAndServiceAdo
{
    void AddReservationServices(IDictionary<int, IList<int>> services);

    IEnumerable<ReservationService> GetReservationServices();
}
