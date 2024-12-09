using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Domains;

/// <summary>
/// This class represents a reservation request.
/// </summary>
public class ReservationRequest : IReservationRequest
{
    private readonly ReservationValidator _validator;
    private readonly ICalendarRepository _calendarRepository;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReservationRequest"/> class.
    /// </summary>
    /// Constructor.
    /// <param name="validator">The reservation validator.</param>
    /// <param name="calendarRepository">The calendar repository.</param>
    public ReservationRequest(ReservationValidator validator, ICalendarRepository calendarRepository)
    {
        _validator = validator;
        _calendarRepository = calendarRepository;
    }

    public bool IsValidReservation(Reservation reservation)
    {
        return _validator.IsValidReservation(reservation);
    }

    public void AddReservation(Reservation reservation, ISet<int> selectedServices)
    {
        _calendarRepository.AddReservationAndServices(reservation, selectedServices);
    }
}
