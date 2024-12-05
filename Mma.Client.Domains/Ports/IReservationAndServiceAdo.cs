using Mma.Client.Domains.Entities;

namespace Mma.Client.Domains.Ports;

public interface IReservationAndServiceAdo
{
    void AddReservationServices(IDictionary<int, IList<int>> services);

    IList<Service> GetReservationServices(int idReservation);
}
