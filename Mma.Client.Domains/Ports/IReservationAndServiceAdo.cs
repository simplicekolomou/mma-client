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
}
