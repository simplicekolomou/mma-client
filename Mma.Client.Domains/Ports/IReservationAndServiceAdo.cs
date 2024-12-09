using Mma.Client.Domains.Entities;

namespace Mma.Client.Domains.Ports;

/// <summary>
/// This interface defines methods for adding or loading services linked to a reservation.
/// </summary>
public interface IReservationAndServiceAdo
{
    /// <summary>
    /// This method adds services to a reservation.
    /// </summary>
    /// <param name="services">Thes services to be added.</param>
    void AddReservationServices(IDictionary<int, IList<int>> services);

    /// <summary>
    /// This method loads the services linked to a reservation.
    /// </summary>
    /// <param name="idReservation">The reservation's id.</param>
    /// <returns>Returns a list of all services linked to the reservation whose id is passed as a parameter.</returns>
    IList<Service> GetReservationServices(int idReservation);
}
