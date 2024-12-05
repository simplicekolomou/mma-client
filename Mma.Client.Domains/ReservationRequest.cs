using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Domains;

public class ReservationRequest : IReservationRequest
{
    private readonly ReservationValidator _validator;
    private readonly ICalendarRepository _calendarRepository;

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
