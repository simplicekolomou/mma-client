using System.Data;
using System.Data.SQLite;
using Mma.Client.Domains.entities;
using Mma.Client.Infrastructures.DbStorage;

namespace Mma.Client.Infrastructures.Tests.DbStorage;

[TestFixture]
[TestOf(typeof(UserAdoImp))]
public class UserAdoImpTest
{

    private IDbConnection _connection;
    private UserAdoImp _userAdoImp;
    private readonly string providerName = "System.Data.SQLite";
    private string dbPath = Path.Combine("DbStorage", "DbTest", "dbTest.sqlite");
    private const string connectionString = "Data Source=dbPath;Version=3;";
    private ConnexionManager _connexionManager;

    [SetUp]
    public void SetUp()
    {
        _connexionManager = new ConnexionManager(connectionString, providerName);
        _connection = _connexionManager.GetOpenConnection();
        var createTableQuery = File.ReadAllText(Path.Combine("Resources", "schema.sql"));
        using (var command = _connection.CreateCommand())
        {
            command.CommandText = createTableQuery;
            command.ExecuteNonQuery();
        }
        _userAdoImp = new UserAdoImp(_connexionManager);
    }

    [TearDown]
    public void TearDown()
    {
        _connexionManager.Dispose();
        _connection.Dispose();
    }

    [Test]
    public void GetAll_ShouldReturnAllUsers()
    {
        var insertQuery = @"
            INSERT INTO members (matricule, name, email) VALUES
            ('A123456', 'John Doe', 'john.doe@example.com'),
            ('A123457', 'Jane Smith', 'jane.smith@example.com');
        ";

        using (IDbCommand command = _connection.CreateCommand())
        {
            command.CommandText = insertQuery;
            command.ExecuteNonQuery();
        }

        var users = _userAdoImp.GetAll();

        Assert.That(users, Has.Exactly(2).Items);
        Assert.That(users, Has.Some.Matches<User>(u => u.Matricule == "A123456" && u.Name == "John Doe" && u.Email == "john.doe@example.com"));
        Assert.That(users, Has.Some.Matches<User>(u => u.Matricule == "123457" && u.Name == "Jane Smith" && u.Email == "jane.smith@example.com"));
    }

    [Test]
    public void GetById_ShouldReturnUser_WhenUserExists()
    {
        var insertQuery = @"
            INSERT INTO members (matricule, name, email) VALUES
            ('123', 'John Doe', 'john.doe@example.com');
        ";

        using (IDbCommand command = _connection.CreateCommand())
        {
            command.CommandText = insertQuery;
            command.ExecuteNonQuery();
        }

        var user = _userAdoImp.GetById("123");

        Assert.That(user, Is.Not.Null);
        Assert.That(user.Matricule, Is.EqualTo("123"));
        Assert.That(user.Name, Is.EqualTo("John Doe"));
        Assert.That(user.Email, Is.EqualTo("john.doe@example.com"));
    }

    [Test]
    public void GetById_ShouldReturnNull_WhenUserDoesNotExist()
    {
        var user = _userAdoImp.GetById("999");

        Assert.That(user, Is.Null);
    }
}
