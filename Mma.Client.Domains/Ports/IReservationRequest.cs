using Mma.Client.Domains.Entities;

namespace Mma.Client.Domains.Ports;

/// <summary>
/// This interface is used to define the contract for the reservation request.
/// </summary>
public interface IReservationRequest
{
    /// <summary>
    /// This method is used to validate the reservation.
    /// </summary>
    /// <param name="reservation">The reservation to be validate.</param>
    /// <returns>Returns true if the reservation is valid, false otherwise.</returns>
    bool IsValidReservation(Reservation reservation);

    /// <summary>
    /// This method is used to add a reservation afther the validation.
    /// </summary>
    /// <param name="reservation">The reservation to be added.</param>
    /// <param name="services">The Services associated with reservation.</param>
    void AddReservation(Reservation reservation, ISet<int> services);
}
