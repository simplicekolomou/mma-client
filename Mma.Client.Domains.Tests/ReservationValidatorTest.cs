using Mma.Client.Domains.entities;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Exceptions;
using Mma.Client.Domains.Ports;
using NSubstitute;

namespace Mma.Client.Domains.Tests;

[TestFixture]
[TestOf(typeof(ReservationValidator))]
public class ReservationValidatorTest
{
    private ICalendarRepository _calendarRepository;
    private UserValidator _userValidator;
    private RoomValidator _roomValidator;
    private CapacityValidator _capacityValidator;
    private AvailabilityValidator _availabilityValidator;
    private ReservationRequest _reservationRequest;
    private IUserAndRoomAdo<Room> _rooms;
    private IUserAndRoomAdo<User> _users;
    private IMyCalendar _calendar;
    private ReservationValidator _reservationValidator;
    private Reservation _reservation;
    private User _user;
    private Room _room;

    [SetUp]
    public void SetUp()
    {
        _calendar = Substitute.For<IMyCalendar>();
        _calendarRepository = Substitute.For<ICalendarRepository>();
        _users = Substitute.For<IUserAndRoomAdo<User>>();
        _rooms = Substitute.For<IUserAndRoomAdo<Room>>();
        _roomValidator = Substitute.For<RoomValidator>(_rooms);
        _userValidator = Substitute.For<UserValidator>(_users);
        _capacityValidator = Substitute.For<CapacityValidator>(_rooms);
        _availabilityValidator = new AvailabilityValidator();
        _reservationRequest = new ReservationRequest(_reservationValidator, _calendarRepository);
        _reservationValidator = new ReservationValidator(_userValidator, _roomValidator, _capacityValidator, _availabilityValidator, _calendar);
        _reservation = new Reservation( "LC1", "A123456", DateOnly.FromDateTime(DateTime.Now), new Slot(new TimeOnly(9, 0), new TimeOnly(10, 0)), "Description", 9);
        _user = new User("A123456", "Jhon Doe", "exemple@gmail.com");
        _room = new Room("LC1", "Room 1", 5);
    }

    [Test]
    public void Should_throws_notFoundUserException_when_user_not_found()
    {
        _users.GetAll().Returns(new List<User>());

        Assert.Throws<NotFoundUserException>(() => _reservationValidator.IsValidReservation(_reservation));
    }

    [Test]
    public void Should_throws_notFoundRoomException_when_room_not_found()
    {
        _users.GetAll().Returns(new List<User> { _user });
        _rooms.GetAll().Returns(new List<Room>());

        Assert.Throws<NotFoundRoomException>(() => _reservationValidator.IsValidReservation(_reservation));
    }

    [Test]
    public void Should_throws_OutOfCapacityException_when_room_capacity_is_not_sufficient()
    {
        _users.GetAll().Returns(new List<User> { _user });
        _rooms.GetAll().Returns(new List<Room> { _room });
        _rooms.GetById("LC1").Returns(_room);

        Assert.Throws<OutOfCapacityException>(() => _reservationValidator.IsValidReservation(_reservation));
    }

    [Test]
    public void Should_return_true_when_reservation_is_valid()
    {
        Reservation reservation = new Reservation("LC1", "A123456", DateOnly.FromDateTime(DateTime.Now), new Slot(new TimeOnly(9, 0), new TimeOnly(10, 0)), "Description", 3);

        _users.GetAll().Returns(new List<User> { _user });
        _rooms.GetAll().Returns(new List<Room> { _room });
        _calendar.BuildCalendar("LC1", reservation.Date).Returns(new Dictionary<Slot, Availability> { { new Slot(new TimeOnly(11, 0), new TimeOnly(12, 0)), Availability.Available } });
        _rooms.GetById("LC1").Returns(_room);
        _users.GetById("A123457").Returns(_user);
        var result = _reservationValidator.IsValidReservation(reservation);

        Assert.That(result, Is.True);
    }

    [Test]
    public void Should_call_addEvent_when_reservation_is_valid()
    {
        Reservation reservation = new Reservation("LC1", "A123456", DateOnly.FromDateTime(DateTime.Now), new Slot(new TimeOnly(9, 0), new TimeOnly(10, 0)), "Description", 3);

        _users.GetAll().Returns(new List<User> { _user });
        _rooms.GetAll().Returns(new List<Room> { _room });
        _calendar.BuildCalendar("LC1", reservation.Date).Returns(new Dictionary<Slot, Availability> { { new Slot(new TimeOnly(11, 0), new TimeOnly(12, 0)), Availability.Available } });
        _rooms.GetById("LC1").Returns(_room);
        _users.GetById("A123457").Returns(_user);
        var services = new HashSet<int>(); // Assurez-vous que ce HashSet contient les valeurs appropriées
        _reservationRequest.AddReservation(reservation, services);

        _calendarRepository.Received(1).AddReservationAndServices(reservation, services);
    }

    [Test]
    public void Should_throws_OccupiedException_when_room_occupied()
    {
        Room room = new Room("LC2", "Room 1", 15);
        Reservation reservation = new Reservation("LC2", "A123457", DateOnly.FromDateTime(DateTime.Now), new Slot(new TimeOnly(9, 0), new TimeOnly(10, 0)), "Description", 9);
        User user2 = new User("A123457", "Jane Doe", "");

        _users.GetAll().Returns(new List<User> { user2 });
        _rooms.GetAll().Returns(new List<Room> { room });
        _rooms.GetById("LC2").Returns(room);
        _calendar.BuildCalendar(reservation.IdRoom, reservation.Date).Returns(new Dictionary<Slot, Availability> { { new Slot(new TimeOnly(9, 0), new TimeOnly(10, 0)), Availability.Occupied } });
        _calendar.VerifyAvailability(room.IdRoom, reservation.Date, reservation.Slot).Returns(new Reservation("LC2", "A123457", DateOnly.FromDateTime(DateTime.Now), new Slot(new TimeOnly(9, 0), new TimeOnly(10, 0)), "Description", 9));

        Assert.Throws<OccupiedException>(() => _reservationValidator.IsValidReservation(reservation));
    }
}
