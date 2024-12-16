using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Domains.Services;

/// <summary>
/// This class is responsible for managing the reservations and services.
/// </summary>
public class ReservationService : ICalendarRepository
{
    private readonly IReservationAdo _reservationAdo;
    private readonly IReservationAndServiceAdo _reservationServiceAdo;
    private readonly IConnectionManager _connectionManager;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReservationService"/> class.
    /// Constructor of the class.
    /// </summary>
    /// <param name="reservationAdo">The reservation ado.</param>
    /// <param name="reservationServiceAdo">The reservation service ado.</param>
    /// <param name="connectionManager">The connexion manager.</param>
    public ReservationService(IReservationAdo reservationAdo, IReservationAndServiceAdo reservationServiceAdo, IConnectionManager connectionManager)
    {
        _reservationAdo = reservationAdo;
        _reservationServiceAdo = reservationServiceAdo;
        _connectionManager = connectionManager;
    }

    public IEnumerable<Reservation> LoadEventsForRoom(string idRoom, DateOnly date)
    {
        return _reservationAdo.LoadReservationsForToday(idRoom, date);
    }

    public void AddReservationAndServices(Reservation reservation, ISet<int> selectedServices)
    {
        try
        {
            _connectionManager.BeginTransaction();
            int reservationId = _reservationAdo.AddReservation(reservation);
            var services = PrepareServices(reservationId, selectedServices);
            _reservationServiceAdo.AddReservationServices(services);
            _connectionManager.CommitTransaction();
        }
        catch (Exception)
        {
            _connectionManager.RollbackTransaction();
        }
    }

    private IDictionary<int, IList<int>> PrepareServices(int reservationId, ISet<int> selectedServices)
    {
        IDictionary<int, IList<int>> services = new Dictionary<int, IList<int>>();
        services[reservationId] = new List<int>(selectedServices);
        return services;
    }
}
