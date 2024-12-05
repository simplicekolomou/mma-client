using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Domains.Services;

public class ReservationService : ICalendarRepository
{
    private readonly IReservationAdo _reservationAdo;
    private readonly IReservationAndServiceAdo _serviceAdo;

    public ReservationService(IReservationAdo reservationAdo, IReservationAndServiceAdo serviceAdo)
    {
        _reservationAdo = reservationAdo;
        _serviceAdo = serviceAdo;
    }

    public IEnumerable<Reservation> LoadEventsForRoom(string idRoom, DateOnly date)
    {
        return _reservationAdo.LoadReservationsForToday(idRoom, date);
    }

    public void AddReservationAndServices(Reservation reservation, ISet<int> selectedServices)
    {
        int reservationId = _reservationAdo.AddReservation(reservation);
        IDictionary<int, IList<int>> services = PrepareServices(reservationId, selectedServices);
        _serviceAdo.AddReservationServices(services);
    }

    private IDictionary<int, IList<int>> PrepareServices(int reservationId, ISet<int> selectedServices)
    {
        IDictionary<int, IList<int>> services = new Dictionary<int, IList<int>>();
        services[reservationId] = new List<int>(selectedServices);
        return services;
    }
}
