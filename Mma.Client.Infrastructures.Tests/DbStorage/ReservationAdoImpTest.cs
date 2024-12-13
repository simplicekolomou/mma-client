using System.Data;
using Mma.Client.Domains;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;
using Mma.Client.Infrastructures.DbStorage;

namespace Mma.Client.Infrastructures.Tests.DbStorage;

[TestFixture]
[TestOf(typeof(ReservationAdoImp))]
public class ReservationAdoImpTest
{
    private ReservationAdoImp _reservationAdoImp;
    private IConnectionManager _connectionManager;
    private static readonly string DbPath = Path.Combine("DbStorage", "DbTest", "dbTest.sqlite");
    private readonly string _connectionString = $"Data Source={DbPath};Version=3;";

    [SetUp]
    public void SetUp()
    {
        _connectionManager = new SqliteConnectionManager(_connectionString);
        _reservationAdoImp = new ReservationAdoImp(_connectionManager.CreateConnection("System.Data.SQLite"), "System.Data.SQLite", _connectionManager);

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
    public void AddReservation_ShouldAddReservationAndReturnId()
    {
        var reservation = new Reservation("R01", "A123456", DateOnly.FromDateTime(DateTime.Now), new Slot(TimeOnly.Parse("09:00"), TimeOnly.Parse("10:00")), "Meeting", 5);

        int id = _reservationAdoImp.AddReservation(reservation);

        Assert.That(id, Is.GreaterThan(0));
    }

    [Test]
    public void Should_load_reservation_for_today_whe_reservations_exists()
    {
        var reservation = new Reservation("R01", "A123456", DateOnly.FromDateTime(DateTime.Now), new Slot(TimeOnly.Parse("09:00"), TimeOnly.Parse("10:00")), "Meeting", 5);
        _reservationAdoImp.AddReservation(reservation);

        var reservations = _reservationAdoImp.LoadReservationsForToday("R01", DateOnly.FromDateTime(DateTime.Now));

        Assert.That(reservations, Has.Exactly(1).Items);
        Assert.That(reservations, Has.Some.Matches<Reservation>(r => r.Matricule == "A123456" && r.IdRoom == "R01" && r.Description == "Meeting" && r.NbParticipants == 5));
    }

    [Test]
    public void Should_return_empty_list_when_no_reservations_exist()
    {
        var reservations = _reservationAdoImp.LoadReservationsForToday("R01", DateOnly.FromDateTime(DateTime.Now));

        Assert.That(reservations, Is.Empty);
    }
}
