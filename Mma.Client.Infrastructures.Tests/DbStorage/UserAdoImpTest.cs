using System.Data;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;
using Mma.Client.Infrastructures.DbStorage;

namespace Mma.Client.Infrastructures.Tests.DbStorage;

[TestFixture]
[TestOf(typeof(UserAdoImp))]
public class UserAdoImpTest
{
    private UserAdoImp _userAdoImp;
    private IConnectionManager _connectionManager;
    private static readonly string DbPath = Path.Combine("DbStorage", "DbTest", "dbTest.sqlite");
    private readonly string _connectionString = $"Data Source={DbPath};Version=3;";

    [SetUp]
    public void SetUp()
    {
        _connectionManager = new SqliteConnectionManager(_connectionString);
        _userAdoImp = new UserAdoImp(_connectionManager.CreateConnection( "System.Data.SQLite"));

        // Load database schema
        var dbSchema = File.ReadAllText(Path.Combine("Resources", "schema.sql"));
        using (IDbConnection? connection = _connectionManager.CreateConnection("System.Data.SQLite"))
        {
            using (IDbCommand command = connection.CreateCommand())
            {
                command.CommandText = dbSchema;
                command.ExecuteNonQuery();
            }
        }
    }

    [TearDown]
    public void TearDown()
    {
        using (IDbConnection? connection = _connectionManager.CreateConnection("System.Data.SQLite"))
        {
            using (IDbCommand command = connection.CreateCommand())
            {
                command.CommandText = "DELETE FROM reservations_services; DELETE FROM services; DELETE FROM rooms;";
                command.ExecuteNonQuery();
            }
        }
        _connectionManager.Dispose();
    }

    [Test]
    public void GetAll_ShouldReturnAllUsers()
    {
        const string insertQuery = @"
            INSERT INTO members (matricule, first_name, last_name, email) VALUES
            ('A123456', 'John', 'Doe', 'john.doe@example.com'),
            ('A123457', 'Jane', 'Smith', 'jane.smith@example.com');
        ";

        ExecuteNonQuery(insertQuery);

        var users = _userAdoImp.GetAll();

        Assert.That(users, Has.Exactly(2).Items);
        Assert.That(users, Has.Some.Matches<User>(u =>
            u.Matricule == "A123456" && u.Name == "John Doe" && u.Email == "john.doe@example.com"));
        Assert.That(users, Has.Some.Matches<User>(u =>
            u.Matricule == "A123457" && u.Name == "Jane Smith" && u.Email == "jane.smith@example.com"));
    }

    [Test]
    public void GetById_ShouldReturnUser_WhenUserExists()
    {
        const string insertQuery = @"
            INSERT INTO members (matricule, first_name, last_name, email) VALUES
            ('A123456', 'John', 'Doe', 'john.doe@example.com');
        ";

        ExecuteNonQuery(insertQuery);

        var user = _userAdoImp.GetById("A123456");

        Assert.That(user, Is.Not.Null);
        Assert.That(user.Matricule, Is.EqualTo("A123456"));
        Assert.That(user.Name, Is.EqualTo("John Doe"));
        Assert.That(user.Email, Is.EqualTo("john.doe@example.com"));
    }

    [Test]
    public void GetById_ShouldReturnNull_WhenUserDoesNotExist()
    {
        var user = _userAdoImp.GetById("999");

        Assert.That(user, Is.Null);
    }

    /// <summary>
    /// Helper method to execute a non-query SQL command.
    /// </summary>
    /// <param name="query">The SQL query to execute.</param>
    private void ExecuteNonQuery(string query)
    {
        using (IDbConnection? connection = _connectionManager.CreateConnection("System.Data.SQLite"))
        {
            using (IDbCommand command = connection.CreateCommand())
            {
                command.CommandText = query;
                command.ExecuteNonQuery();
            }
        }
    }
}
