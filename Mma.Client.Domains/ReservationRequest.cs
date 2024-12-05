using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Domains;

public class ReservationRequest : IReservationRequest
{
    private readonly ReservationValidator _validator;
    private readonly IEventDto _mapper;
    private readonly ICalendarRepository _calendarRepository;

    public ReservationRequest(ReservationValidator validator, IEventDto mapper, ICalendarRepository calendarRepository)
    {
        _validator = validator;
        _mapper = mapper;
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
