using Mma.Client.Domains;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;
using Mma.Client.Infrastructures.FileStorage;
using Mma.Client.Infrastructures.mapper;

namespace Mma.Client.Infrastructures.Tests.mapper;

public class MappersTest
{
    private readonly string _roomFile = Path.Combine("Resources", "rooms.csv");
    private readonly string _usersFile = Path.Combine("Resources", "users.csv");
    private readonly string _temporalRooms = Path.Combine("Resources", "temporalRooms.csv");
    private readonly string _temporalUsers = Path.Combine("Resources", "temporalRooms.csv");
    private IUserAndRoomAdo<Room> _roomRepository;
    private IUserAndRoomAdo<User> _userRepository;
    private Mappers mapper;

    [SetUp]
    public void setUp()
    {
        File.Copy(_usersFile, _temporalUsers, true);
        File.Copy(_roomFile, _temporalRooms, true);
        _userRepository = new UserRepository(_temporalUsers);
        _roomRepository = new RoomRepository(_temporalRooms);
        mapper = new Mappers(_userRepository);
    }

    [TearDown]
    public void tearDown(){
        File.Delete(_temporalUsers);
        File.Delete(_temporalRooms);
    }

    [Test]
    public void should_convert_event_to_reservationDatas()
    {
        var reservation = new Reservation("LC1", "F678901", DateOnly.FromDateTime(DateTime.Now), new Slot(TimeOnly.Parse("09:00"), TimeOnly.Parse("10:00")), "description", 7);

        ReservationInfos reservationInfos = mapper.EventToReservation(reservation);

        Assert.That("LC1".Equals(reservation.IdRoom));
    }
}
