using Mma.Client.Domains.entities;
using Mma.Client.Domains.Services;
using Mma.Client.Infrastructures.exceptions;

namespace Mma.Client.Infrastructures.Tests;

[TestFixture]
[TestOf(typeof(UserRepository))]
public class UserRepositoryTest
{
    private readonly string _path = Path.Combine("../../../", "resources", "users.csv");
    private readonly string _temporalPath = Path.Combine("../../../", "resources", "temporalUsers.csv");
    private ICsvRepository<User> _userRepository;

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
    public void should_parse_line_to_user()
    {
        // Arrange

        // Act
        IEnumerable<User> users = _userRepository.Load();

        // Assert
        Assert.That(users.Count(), Is.EqualTo(10));
        Assert.That(users, Does.Contain(new User("A123456", "Jean Dupont", "j.dupont@helmo.be")));
    }

    [Test]
    public void should_throw_InvalidFileException_when_file_path_is_null(){
        Assert.Throws<InvalidFilePathException>(() => {
            new UserRepository(null);
        }, "chemin inexistant");
    }
}
