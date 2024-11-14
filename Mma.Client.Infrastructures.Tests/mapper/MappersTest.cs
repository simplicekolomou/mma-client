using Mma.Client.Domains;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Services;
using Mma.Client.Infrastructures.mapper;

namespace Mma.Client.Infrastructures.Tests.mapper;

public class MappersTest
{
    private readonly string _roomFile = Path.Combine("Resources", "rooms.csv");
    private readonly string _usersFile = Path.Combine("Resources", "users.csv");
    private readonly string _temporalRooms = Path.Combine("Resources", "temporalRooms.csv");
    private readonly string _temporalUsers = Path.Combine("Resources", "temporalRooms.csv");
    private ICsvRepository<Room> _roomRepository;
    private ICsvRepository<User> _userRepository;
    private IAllRooms _allRooms;
    private IAllUsers _allUsers;
    private Mappers mapper;

    [SetUp]
    public void setUp()
    {
        File.Copy(_usersFile, _temporalUsers, true);
        File.Copy(_roomFile, _temporalRooms, true);
        _userRepository = new UserRepository(_temporalUsers);
        _roomRepository = new RoomRepository(_temporalRooms);
        _allUsers = new AllUsers(_userRepository);
        _allRooms = new AllRooms(_roomRepository);
        mapper = new Mappers(_allUsers, _allRooms);
    }

    [TearDown]
    public void tearDown(){
        File.Delete(_temporalUsers);
        File.Delete(_temporalRooms);
    }

    [Test]
    public void should_convert_event_to_reservationDatas()
    {
        var user = new User("F678901", "", "example@gmail.com");
        var myEvent = new Event("LC1", DateOnly.FromDateTime(DateTime.Now), new Slot(TimeOnly.Parse("09:00"), TimeOnly.Parse("10:00")), "description", user);

        ReservationInfos reservation = mapper.EventToReservation(myEvent);

        Assert.That("LC1".Equals(reservation.IdRoom));
    }

    [Test]
    public void should_convert_reservation_to_event() {
        Reservation reservation = new Reservation("LC1", "F678901", DateOnly.FromDateTime(DateTime.Now), new Slot(TimeOnly.Parse("09:00"), TimeOnly.Parse("10:00")), "description", 12);
        Event myEvent = mapper.ReservationToEvent(reservation);
        Assert.That(myEvent.Slot.Equals(reservation.Slot));
        Assert.That(myEvent.IdRoom.Equals(reservation.IdRoom));
    }
}
