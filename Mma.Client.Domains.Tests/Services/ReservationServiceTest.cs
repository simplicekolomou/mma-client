using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;
using NSubstitute;
using ReservationService = Mma.Client.Domains.Services.ReservationService;

namespace Mma.Client.Domains.Tests.Services;

[TestFixture]
[TestOf(typeof(ReservationService))]
public class ReservationServiceTest
{
    private IReservationAdo _reservationAdo;
    private IReservationAndServiceAdo _reservationServiceAdo;
    private ReservationService _reservationService;
    private IConnectionManager _connectionManager;

    [SetUp]
    public void SetUp()
    {
        _reservationAdo = Substitute.For<IReservationAdo>();
        _reservationServiceAdo = Substitute.For<IReservationAndServiceAdo>();
        _connectionManager = Substitute.For<IConnectionManager>();
        _reservationService = new ReservationService(_reservationAdo, _reservationServiceAdo, _connectionManager);
    }

    /*[Test]
    public void Should_LoadEventsForRoom_Returns_Correct_Reservations()
    {
        var date = DateOnly.FromDateTime(DateTime.Now);
        var reservations = new List<Reservation>
        {
            new Reservation { IdRoom = 1, RoomId = "R001", Date = date },
            new Reservation { IdRoom = 2, RoomId = "R001", Date = date }
        };

        _reservationAdo.LoadReservationsForToday("R001", date).Returns(reservations);

        var result = _reservationService.LoadEventsForRoom("R001", date);

        Assert.That(result, Is.EqualTo(reservations));
    }*/

    [Test]
    public void Should_addReservationAndServices_adds_reservation_and_services()
    {
        var reservation = new Reservation("R001", "A123456", DateOnly.FromDateTime(DateTime.Now), new Slot(new TimeOnly(9, 0), new TimeOnly(10, 0)), "Description", 9);
        var selectedServices = new HashSet<int> { 1, 2 };

        _reservationAdo.AddReservation(reservation).Returns(1);

        _reservationService.AddReservationAndServices(reservation, selectedServices);

        _reservationAdo.Received(1).AddReservation(reservation);
        _reservationServiceAdo.Received(1).AddReservationServices(Arg.Is<IDictionary<int, IList<int>>>(d => d[1].SequenceEqual(selectedServices)));
    }
}
