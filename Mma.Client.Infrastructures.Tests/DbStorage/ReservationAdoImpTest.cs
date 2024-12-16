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
    private IDbConnection _connection;
    private static readonly string DbPath = Path.Combine("DbStorage", "DbTest", "dbTest.sqlite");
    private readonly string _connectionString = $"Data Source={DbPath};Version=3;";

    [SetUp]
    public void SetUp()
    {
        _connectionManager = new SqliteConnectionManager(_connectionString);
        _connection = _connectionManager.CreateConnection("System.Data.SQLite");
        _reservationAdoImp = new ReservationAdoImp(_connectionManager.CreateConnection("System.Data.SQLite"), "System.Data.SQLite", _connectionManager);

        // Load database schema
        var dbSchema = File.ReadAllText(Path.Combine("Resources", "schema.sql"));
        using (IDbCommand command = _connection.CreateCommand())
        {
            command.CommandText = dbSchema;
            command.ExecuteNonQuery();
        }
    }

    [TearDown]
    public void TearDown()
    {
        // Assurez-vous que toutes les transactions sont terminées
        _connectionManager.RollbackTransaction();

        using (IDbCommand command = _connection.CreateCommand())
        {
            command.CommandText = "DELETE FROM reservations_services; DELETE FROM services; DELETE FROM rooms;";
            command.ExecuteNonQuery();
        }
        _connectionManager.Dispose();
        _connection.Dispose();
    }

    [Test]
    public void AddReservation_ShouldAddReservationAndReturnId()
    {
        var reservation = new Reservation("R01", "A123456", DateOnly.FromDateTime(DateTime.Now), new Slot(TimeOnly.Parse("09:00"), TimeOnly.Parse("10:00")), "Meeting", 5);

        _connectionManager.BeginTransaction();
        int id = _reservationAdoImp.AddReservation(reservation);

        Assert.That(id, Is.GreaterThan(0));
    }

    /*[Test]
    public void Should_load_reservation_for_today_whe_reservations_exists()
    {
        DateOnly date = new DateOnly(2024, 12, 13);
        var reservation = new Reservation("R01", "A123456", date, new Slot(TimeOnly.Parse("09:00"), TimeOnly.Parse("10:00")), "Meeting", 5);
        _connectionManager.BeginTransaction();
        int id = _reservationAdoImp.AddReservation(reservation);
        _connectionManager.CommitTransaction();

        var reservations = _reservationAdoImp.LoadReservationsForToday("R01", date);

        Assert.That(reservations, Has.Exactly(1).Items);
        Assert.That(reservations, Has.Some.Matches<Reservation>(r => r.Matricule == "A123456" && r.IdRoom == "R01" && r.Description == "Meeting" && r.NbParticipants == 5));
    }*/

    [Test]
    public void Should_return_empty_list_when_no_reservations_exist()
    {
        var reservations = _reservationAdoImp.LoadReservationsForToday("R01", DateOnly.FromDateTime(DateTime.Now));

        Assert.That(reservations, Is.Empty);
    }
}
