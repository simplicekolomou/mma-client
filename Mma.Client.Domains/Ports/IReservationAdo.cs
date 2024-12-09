using Mma.Client.Domains.Entities;

namespace Mma.Client.Domains.Ports;

/// <summary>
/// This interface is used to define the contract for the Reservation Ado.
/// </summary>
public interface IReservationAdo
{
    /// <summary>
    /// This method is responsible for adding a reservation to the database.
    /// </summary>
    /// <param name="reservation">The reservation to be added.</param>
    /// <returns>Returns the id of the added reservation.</returns>
    int AddReservation(Reservation reservation);

    /// <summary>
    /// This method is responsible for loading the reservations for a given room and date.
    /// </summary>
    /// <param name="idRoom">The id of room where reservations are made.</param>
    /// <param name="date">The date.</param>
    /// <returns>Returns the list of bookings for this room for this date. Returns an empty list if there are no reservations.</returns>
    IEnumerable<Reservation> LoadReservationsForToday(string idRoom, DateOnly date);
}
