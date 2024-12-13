using System.Data;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;
using Mma.Client.Infrastructures.DbStorage;

namespace Mma.Client.Infrastructures.Tests.DbStorage;

[TestFixture]
[TestOf(typeof(RoomAdoImp))]
public class RoomAdoImpTest
{
    private RoomAdoImp _roomAdoImp;
    private IConnectionManager _connectionManager;
    private static readonly string DbPath = Path.Combine("DbStorage", "DbTest", "dbTest.sqlite");
    private readonly string _connectionString = $"Data Source={DbPath};Version=3;";

    [SetUp]
    public void SetUp()
    {
        _connectionManager = new SqliteConnectionManager(_connectionString);
        _roomAdoImp = new RoomAdoImp(_connectionManager.CreateConnection("System.Data.SQLite"));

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
    public void GetById_ShouldReturnRoom_WhenRoomExists()
    {
        // Add test data to the database
        const string insertQuery = @"
        INSERT INTO rooms (id_room, name, capacity) VALUES
        ('R001', 'Room 1', 10),
        ('R002', 'Room 2', 20);
    ";

        ExecuteNonQuery(insertQuery);

        // Retrieve the room by ID
        var room = _roomAdoImp.GetById("R001");

        // Assertions to verify that the room is correctly retrieved
        Assert.That(room, Is.Not.Null);
        Assert.That(room.Name, Is.EqualTo("Room 1"));
        Assert.That(room.Capacity, Is.EqualTo(10));
    }

    [Test]
    public void GetById_ShouldReturnNull_WhenRoomDoesNotExist()
    {
        var room = _roomAdoImp.GetById("R10");

        Assert.That(room, Is.Null);
    }

    [Test]
    public void GetAll_ShouldReturnAllRooms()
    {
        var insertQuery = @"
            INSERT INTO rooms (id_room, name, capacity) VALUES
            ('R01', 'Room 1', 10),
            ('R02', 'Room 2', 20);
        ";

        ExecuteNonQuery(insertQuery);

        var rooms = _roomAdoImp.GetAll();

        Assert.That(rooms, Has.Exactly(2).Items);
        Assert.That(rooms, Has.Some.Matches<Room>(r => r.IdRoom == "R01" && r.Name == "Room 1" && r.Capacity == 10));
        Assert.That(rooms, Has.Some.Matches<Room>(r => r.IdRoom == "R02" && r.Name == "Room 2" && r.Capacity == 20));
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
