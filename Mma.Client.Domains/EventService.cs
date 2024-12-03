using Mma.Client.Domains.Services;

namespace Mma.Client.Domains;

public class EventService
{
    private readonly ICalendarRepository _calendarRepository;
    private readonly IEventDto _mapper;

    public EventService(ICalendarRepository calendarRepository, IEventDto mapper)
    {
        _calendarRepository = calendarRepository;
        _mapper = mapper;
    }

    public void AddReservationEvent(Reservation reservation)
    {
        var eventToAdd = _mapper.ReservationToEvent(reservation);
        _calendarRepository.AddEvent(eventToAdd);
    }
}
