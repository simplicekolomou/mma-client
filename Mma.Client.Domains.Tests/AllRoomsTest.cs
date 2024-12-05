using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;
using NSubstitute;

namespace Mma.Client.Domains.Tests;

[TestFixture]
[TestOf(typeof(AllRooms))]
public class AllRoomsTest
{
    private IUserAndRoomAdo<Room> _repository;
    private AllRooms _allRooms;
    private Room _room1, _room2;

    [SetUp]
    public void SetUp()
    {
        _room1 = new Room("R001", "Room 1", 10);
        _room2 = new Room("R002", "Room 2", 20);
        _repository = Substitute.For<IUserAndRoomAdo<Room>>();
    }

    [Test]
    public void Should_return_correct_rooms_number()
    {
        // Simuler le chargement de plusieurs salles
        _repository.GetAll().Returns(new List<Room>{_room1, _room2});

        _allRooms = new AllRooms(_repository);

        // Vérifier que les salles ont été chargées correctement
        Assert.That(_allRooms.GetRooms().Count, Is.EqualTo(2));
        Assert.That(_allRooms.GetRooms(), Is.EqualTo(new List<Room> { _room1, _room2 }).AsCollection);
    }

    [Test]
    public void Should_construct_empty_list_when_repository_is_null()
    {
        // Simuler un fichier vide
        _repository.GetAll().Returns(new List<Room>());

        _allRooms = new AllRooms(_repository);

        // Vérifier que la liste des salles est vide
        Assert.That(_allRooms.GetRooms().Count(), Is.EqualTo(0));
    }
    [Test]
    public void Should_return_null_when_room_id_found() {
        // Simuler le chargement de plusieurs salles
        _repository.GetAll().Returns(new List<Room>{_room1, _room2});

        _allRooms = new AllRooms(_repository);

        // Vérifier que la recherche par ID retourne la salle correcte
        Room foundRoom = _allRooms.GetRoomById("R001");
        Assert.That(foundRoom, Is.Not.Null);
        Assert.That("Room 1" == foundRoom.Name);
    }

    [Test]
    public void Should_return_null_when_room_id_not_found() {
        // Simuler le chargement de plusieurs salles
        _repository.GetAll().Returns(new List<Room>{_room1, _room2});

        _allRooms = new AllRooms(_repository);

        // Vérifier que la recherche par ID ne trouve pas une salle non existante
        Room foundRoom = _allRooms.GetRoomById("R003");
        Assert.That(foundRoom, Is.Null);
    }
}
