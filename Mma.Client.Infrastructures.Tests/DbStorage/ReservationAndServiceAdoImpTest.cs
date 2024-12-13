using System.Data;
using Mma.Client.Domains.Ports;
using Mma.Client.Infrastructures.DbStorage;

namespace Mma.Client.Infrastructures.Tests.DbStorage;

[TestFixture]
[TestOf(typeof(ReservationAndServiceAdoImp))]
public class ReservationAndServiceAdoImpTest
{
    private ReservationAndServiceAdoImp _reservationAndServiceAdoImp;
    private IConnectionManager _connectionManager;
    private static readonly string DbPath = Path.Combine("Resources", "DbTest", "dbTest.sqlite");
    private readonly string _connectionString = $"Data Source={DbPath};Version=3;";

    [SetUp]
    public void SetUp()
    {
        _connectionManager = new SqliteConnectionManager(_connectionString);
        _reservationAndServiceAdoImp = new ReservationAndServiceAdoImp(_connectionManager.CreateConnection("System.Data.SQLite"));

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
    public void AddReservationServices_ShouldAddServices()
    {
        var services = new Dictionary<int, IList<int>>
        {
            { 1, new List<int> { 1, 2 } }
        };

        _reservationAndServiceAdoImp.AddReservationServices(services);

        // Verify that the services were added
        using (IDbConnection? connection = _connectionManager.CreateConnection("System.Data.SQLite"))
        {
            string query = "SELECT COUNT(*) FROM reservations_services WHERE id_reservation = 1";
            using (IDbCommand command = connection.CreateCommand())
            {
                command.CommandText = query;
                int count = Convert.ToInt32(command.ExecuteScalar());
                Assert.That(count, Is.EqualTo(2));
            }
        }
    }
}
