using Mma.Client.Domains.entities;
using Mma.Client.Domains.Services;
using Mma.Client.Infrastructures.exceptions;

namespace Mma.Client.Infrastructures.Tests;

[TestFixture]
[TestOf(typeof(RoomRepository))]
public class RoomRepositoryTest
{
    private readonly string _path = Path.Combine("../../../", "resources", "rooms.csv");
    private readonly string _temporalPath = Path.Combine("../../../", "resources", "temporalRooms.csv");
    private ICsvRepository<Room> _roomRepository;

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
    public void should_parse_line_to_room()
    {
        // Arrange

        // Act
        IEnumerable<Room> rooms = _roomRepository.Load();

        // Assert
        Assert.That(rooms.Count(), Is.EqualTo(4));
        Assert.That(rooms, Does.Contain(new Room("LC1", "Learning Center 1", 20)));
    }

    [Test]
    public void should_throw_InvalidFileException_when_file_path_is_null(){
        Assert.Throws<InvalidFilePathException>(() => {
            new RoomRepository(null);
        }, "chemin inexistant");
    }
}
