using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;
using Mma.Client.Infrastructures.exceptions;
using Mma.Client.Infrastructures.FileStorage;
using NSubstitute;

namespace Mma.Client.Infrastructures.Tests.FileStorage;

[TestFixture]
[TestOf(typeof(RoomRepository))]
public class RoomRepositoryTest
{
    private readonly string _path = Path.Combine("Resources", "rooms.csv");
    private readonly string _temporalPath = Path.Combine("Resources", "temporalRooms.csv");
    private IUserAndRoomAdo<Room> _roomRepository;

    [SetUp]
    public void Setup()
    {
        _roomRepository = new RoomRepository(_path);
        // Copie du fichier source vers le fichier temporaire
        File.Copy(_path, _temporalPath, true);
    }

    [TearDown]
    public void Teardown()
    {
        // Suppression du fichier temporaire après chaque test
        if (File.Exists(_temporalPath))
        {
            File.Delete(_temporalPath);
        }
    }

    [Test]
    public void Should_parse_line_to_room()
    {
        // Arrange

        // Act
        IEnumerable<Room> rooms = _roomRepository.GetAll();

        // Assert
        Assert.That(rooms.Count(), Is.EqualTo(4));
        Assert.That(rooms, Does.Contain(new Room("LC1", "Learning Center 1", 20)));
    }

    [Test]
    public void Should_throw_invalidFileException_when_file_path_is_null(){
        Assert.Throws<InvalidFilePathException>(() => {
            new RoomRepository(null);
        }, "chemin inexistant");
    }

    [Test]
    public void Should_throw_InvalidFileException_when_file_path_is_empty(){
        Assert.Throws<InvalidFilePathException>(() =>
        {
            new RoomRepository("");
        }, "chemin inexistant");
    }

    [Test]
    public void Should_throw_InvalidFileException_when_file_path_is_whitespace(){
        Assert.Throws<InvalidFilePathException>(() => {
            new RoomRepository(" ");
        }, "chemin inexistant");
    }

    [Test]
    public void Should_create_instance_of_RoomRepository_when_path_is_correct(){
        Assert.That(!_roomRepository.Equals(null));
    }

    [Test]
    public void Should_parse_line_to_room_if_correct()
    {
        // Arrange
        string line = "R01,Meetting room,5";
        Room expectedRoom = new Room("R01", "Meetting room", 5);
        var roomRepository = new RoomRepository(_path);

        // Act
        Room room = roomRepository.ParseLine(line);

        // Assert
        Assert.That(room, Is.EqualTo(expectedRoom));
    }

    [Test]
    public void Should_get_room_by_id()
    {
        // Arrange
        string id = "LC1";
        Room expectedRoom = new Room("LC1", "Learning Center 1", 20);

        // Act
        Room room = _roomRepository.GetById(id);

        // Assert
        Assert.That(room, Is.EqualTo(expectedRoom));
    }
}
