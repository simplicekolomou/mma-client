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
    private IAllRooms _allRooms;
    private IMyCalendar _calendar;
    private IEventDto _mapper;
    private ReservationValidator _reservationValidator;
    private Reservation _reservation;
    private User _user;
    private Room _room;

    [SetUp]
    public void SetUp()
    {
        _calendarRepository = Substitute.For<ICalendarRepository>();
        _allUsers = Substitute.For<IAllUsers>();
        _allRooms = Substitute.For<IAllRooms>();
        _calendar = Substitute.For<IMyCalendar>();
        _mapper = Substitute.For<IEventDto>();
        _reservationValidator = new ReservationValidator(_calendarRepository, _allUsers, _allRooms, _calendar, _mapper);
        _reservation = new Reservation( "LC1", "A123456", DateOnly.FromDateTime(DateTime.Now), new Slot(new TimeOnly(9, 0), new TimeOnly(10, 0)), "Description", 9);
        _user = new User("A123456", "Jhon Doe", "exemple@gmail.com");
        _room = new Room("LC1", "Room 1", 5);
    }

    [Test]
    public void Should_throws_notFoundUserException_when_user_not_found()
    {
        _allUsers.GetUsers().Returns(new List<User>());

        Assert.Throws<NotFoundUserException>(() => _reservationValidator.IsValidReservation(_reservation));
    }

    [Test]
    public void Should_throws_notFoundRoomException_when_room_not_found()
    {
        _allUsers.GetUsers().Returns(new List<User> { _user });
        _allRooms.GetRooms().Returns(new List<Room>());

        Assert.Throws<NotFoundRoomException>(() => _reservationValidator.IsValidReservation(_reservation));
    }

    [Test]
    public void Should_throws_OutOfCapacityException_when_room_capacity_is_not_sufficient()
    {
        _allUsers.GetUsers().Returns(new List<User> { _user });
        _allRooms.GetRooms().Returns(new List<Room> { _room });
        _allRooms.GetRoomById("LC1").Returns(_room);

        Assert.Throws<OutOfCapacityException>(() => _reservationValidator.IsValidReservation(_reservation));
    }

    [Test]
    public void Should_throws_OccupiedException_when_room_occupied()
    {
        Room room = new Room("LC2", "Room 1", 15);
        Reservation reservation = new Reservation("LC2", "A123457", DateOnly.FromDateTime(DateTime.Now), new Slot(new TimeOnly(9, 0), new TimeOnly(10, 0)), "Description", 9);
        User user2 = new User("A123457", "Jane Doe", "");
        _allUsers.GetUsers().Returns(new List<User> { user2 });
        _allRooms.GetRooms().Returns(new List<Room> { room });
        _calendar.BuildCalendar("LC2", _reservation.Date).Returns(new Dictionary<Slot, Availability> { { new Slot(new TimeOnly(9, 0), new TimeOnly(10, 0)), Availability.Occupied } });
        _allRooms.GetRoomById("LC2").Returns(room);
        Assert.Throws<OccupiedException>(() => _reservationValidator.IsValidReservation(reservation));
    }

    [Test]
    public void Should_return_true_when_reservation_is_valid()
    {
        Reservation reservation = new Reservation("LC1", "A123456", DateOnly.FromDateTime(DateTime.Now), new Slot(new TimeOnly(9, 0), new TimeOnly(10, 0)), "Description", 3);

        _allUsers.GetUsers().Returns(new List<User> { _user });
        _allRooms.GetRooms().Returns(new List<Room> { _room });
        _calendar.BuildCalendar("LC1", reservation.Date).Returns(new Dictionary<Slot, Availability> { { new Slot(new TimeOnly(11, 0), new TimeOnly(12, 0)), Availability.Available } });
        _allRooms.GetRoomById("LC1").Returns(_room);
        _allUsers.GetUserByMatricule("A123457").Returns(_user);
        var result = _reservationValidator.IsValidReservation(reservation);

        Assert.That(result, Is.True);
    }

    [Test]
    public void Should_call_addEvent_when_reservation_is_valid()
    {
        Reservation reservation = new Reservation("LC1", "A123456", DateOnly.FromDateTime(DateTime.Now), new Slot(new TimeOnly(9, 0), new TimeOnly(10, 0)), "Description", 3);

        _allUsers.GetUsers().Returns(new List<User> { _user });
        _allRooms.GetRooms().Returns(new List<Room> { _room });
        _calendar.BuildCalendar("LC1", reservation.Date).Returns(new Dictionary<Slot, Availability> { { new Slot(new TimeOnly(11, 0), new TimeOnly(12, 0)), Availability.Available } });
        _allRooms.GetRoomById("LC1").Returns(_room);
        _allUsers.GetUserByMatricule("A123457").Returns(_user);
        _reservationValidator.AddReservation(reservation);// IsValidReservation(reservation);

        _calendarRepository.Received(1).AddReservationAndServices(Arg.Any<Event>());
    }
}
