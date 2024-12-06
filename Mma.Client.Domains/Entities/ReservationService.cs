namespace Mma.Client.Domains.Entities;

/// <summary>
/// This record reprensents the relation between a reservation and a service
/// </summary>
/// <param name="IdReservation">The reservation's id.</param>
/// <param name="IdService">The service's id.</param>
public record ReservationService(int IdReservation, int IdService);
