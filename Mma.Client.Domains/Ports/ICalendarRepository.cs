using Mma.Client.Domains.Entities;

namespace Mma.Client.Domains.Ports;

/// <summary>
/// This interface represents the repository for the calendar.
/// </summary>
public interface ICalendarRepository
{
    /// <summary>
    /// This method is used to load the events for a room.
    /// </summary>
    /// <param name="idRoom">The room's id.</param>
    /// <param name="date">The specific date.</param>
    /// <returns>The list of room reservations for that day.</returns>
    IEnumerable<Reservation> LoadEventsForRoom(string idRoom, DateOnly date);

    /// <summary>
    /// This method is used to add the reservation and services to storage.
    /// </summary>
    /// <param name="reservation">The reservation to added.</param>
    /// <param name="services">The associate services to added.</param>
    void AddReservationAndServices(Reservation reservation, ISet<int> services);
}
