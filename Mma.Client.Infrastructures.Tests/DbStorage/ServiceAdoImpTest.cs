using System.Data;
using Mma.Client.Domains.Ports;
using Mma.Client.Infrastructures.DbStorage;

namespace Mma.Client.Infrastructures.Tests.DbStorage;

[TestFixture]
[TestOf(typeof(ServiceAdoImp))]
public class ServiceAdoImpTest
{
    private ServiceAdoImp _serviceAdoImp;
    private IConnectionManager _connectionManager;
    private static readonly string DbPath = Path.Combine("DbStorage", "DbTest", "dbTest.sqlite");
    private readonly string _connectionString = $"Data Source={DbPath};Version=3;";

    [SetUp]
    public void SetUp()
    {
        _connectionManager = new SqliteConnectionManager(_connectionString);
        _serviceAdoImp = new ServiceAdoImp(_connectionManager.CreateConnection("System.Data.SQLite"));
        var dbSchema = File.ReadAllText(Path.Combine("Resources", "schema.sql"));
        using (SqliteConnectionManager connectionManager = new SqliteConnectionManager(_connectionString))
        {
            using (IDbConnection? connection = connectionManager.CreateConnection("System.Data.SQLite"))
            {
                using (IDbCommand command = connection.CreateCommand())
                {
                    command.CommandText = dbSchema;
                    command.ExecuteNonQuery();
                }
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
    public void GetAll_ShouldReturnAllServices()
    {
        var insertQuery = @"
            INSERT INTO services (description) VALUES
            ('Service 1'),
            ('Service 2');
        ";

        using (IConnectionManager connectionManager = new SqliteConnectionManager(_connectionString))
        {
            using (IDbConnection? connection = connectionManager.CreateConnection("System.Data.SQLite"))
            {
                using (IDbCommand command = connection.CreateCommand())
                {
                    command.CommandText = insertQuery;
                    command.ExecuteNonQuery();
                }
            }
        }

        var services = _serviceAdoImp.GetAll();

        Assert.That(services, Has.Exactly(2).Items);
        Assert.That(services, Contains.Key(1).WithValue("Service 1"));
        Assert.That(services, Contains.Key(2).WithValue("Service 2"));
    }

    [Test]
    public void GetById_ShouldReturnService_WhenServiceExists()
    {
        var insertQuery = @"
            INSERT INTO services (description) VALUES
            ('Service 1');
        ";

        using (IConnectionManager connectionManager = new SqliteConnectionManager(_connectionString))
        {
            using (IDbConnection? connection = connectionManager.CreateConnection("System.Data.SQLite"))
            {
                using (IDbCommand command = connection.CreateCommand())
                {
                    command.CommandText = insertQuery;
                    command.ExecuteNonQuery();
                }
            }
        }

        var service = _serviceAdoImp.GetById(1);

        Assert.That(service, Is.Not.Null);
        Assert.That(service.IdService, Is.EqualTo(1));
        Assert.That(service.Description, Is.EqualTo("Service 1"));
    }

    [Test]
    public void GetById_ShouldReturnNull_WhenServiceDoesNotExist()
    {
        var service = _serviceAdoImp.GetById(999);

        Assert.That(service, Is.Null);
    }
}
