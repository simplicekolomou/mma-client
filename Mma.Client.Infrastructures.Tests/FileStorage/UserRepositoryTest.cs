using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;
using Mma.Client.Infrastructures.exceptions;
using Mma.Client.Infrastructures.FileStorage;

namespace Mma.Client.Infrastructures.Tests.FileStorage;

[TestFixture]
[TestOf(typeof(UserRepository))]
public class UserRepositoryTest
{
    private readonly string _path = Path.Combine("Resources", "users.csv");
    private readonly string _temporalPath = Path.Combine("Resources", "temporalUsers.csv");
    private IUserAndRoomAdo<User> _userRepository;

    [SetUp]
    public void Setup()
    {
        _userRepository = new UserRepository(_path);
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
    public void Should_load_line_to_user()
    {
        // Arrange
        User user = new User("A123456", "Jean Dupont", "j.dupont@helmo.be");
        // Act
        IEnumerable<User> users = _userRepository.GetAll();

        // Assert
        Assert.That(users.Count(), Is.EqualTo(10));
        Assert.That(users, Does.Contain(user));
    }

    [Test]
    public void Should_throw_InvalidFileException_when_file_path_is_null()
    {
        Assert.Throws<InvalidFilePathException>(() =>
        {
            new UserRepository(null);
        }, "chemin inexistant");
    }

    [Test]
    public void Should_throw_InvalidFileException_when_file_path_is_empty()
    {
        Assert.Throws<InvalidFilePathException>(() =>
        {
            new UserRepository("");
        }, "chemin inexistant");
    }

    [Test]
    public void Should_throw_InvalidFileException_when_file_path_is_whitespace()
    {
        Assert.Throws<InvalidFilePathException>(() =>
        {
            new UserRepository(" ");
        }, "chemin inexistant");
    }

    [Test]
    public void Should_create_instance_of_UserRepository_when_path_is_correct()
    {
        Assert.That(!_userRepository.Equals(null));
    }

    [Test]
    public void Should_parse_line_to_user()
    {
        // Arrange
        string line = "A123456,Jean,Dupont";
        User expectedUser = new User("A123456", "Jean", "Dupont");
        var userRepository = new UserRepository(_path);

        // Act
        User user = userRepository.ParseLine(line);

        // Assert
        Assert.That(user, Is.EqualTo(expectedUser));
    }

    [Test]
    public void Should_get_user_by_matricule()
    {
        // Arrange
        string matricule = "A123456";
        User expectedUser = new User("A123456","Jean Dupont","j.dupont@helmo.be");

        // Act
        User user = _userRepository.GetById(matricule);

        // Assert
        Assert.That(user, Is.EqualTo(expectedUser));
    }
}
