using Mma.Client.Domains.Services;

namespace Mma.Client.Domains;

public class ReservationRequest : IReservationRequest
{
    private readonly ReservationValidator _validator;
    private readonly EventService _eventService;

    public ReservationRequest(ReservationValidator validator, EventService eventService)
    {
        _validator = validator;
        _eventService = eventService;
    }

    public bool IsValidReservation(Reservation reservation)
    {
        return _validator.IsValidReservation(reservation);
    }

    public void AddReservation(Reservation reservation)
    {
        _eventService.AddReservationEvent(reservation);
    }
}
