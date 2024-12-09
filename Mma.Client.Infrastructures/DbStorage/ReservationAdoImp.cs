using System.Globalization;
using Mma.Client.Domains;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;
using MySql.Data.MySqlClient;

namespace Mma.Client.Infrastructures.DbStorage;

/// <summary>
/// This class is responsible for managing the reservation data in the database.
/// </summary>
public class ReservationAdoImp : IReservationAdo
{
    private readonly ConnexionManager _connexionManager;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReservationAdoImp"/> class.
    /// </summary>
    /// <param name="connexionManager">The connection manager.</param>
    public ReservationAdoImp(ConnexionManager connexionManager)
    {
        _connexionManager = connexionManager;
    }

    public int AddReservation(Reservation reservation)
    {
        using (var connection = (MySqlConnection)_connexionManager.GetOpenConnection())
        {
            string query = "INSERT INTO reservations (matricule, id_room, date_start, start_time, end_time, description, number_of_people)"
                           + "VALUES (@matricule, @idRoom, @date, @startTime, @endTime, @description, @numberOfPeople)";

            string formattedDate = reservation.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            _connexionManager.BeginTransaction();
            try
            {
                ExecuteInsertCommand(connection, query, reservation, formattedDate);
                int id = GetLastInsertId(connection);
                _connexionManager.CommitTransaction();
                return id;
            }
            catch(MySqlException e)
            {
                _connexionManager.RollbackTransaction();
                throw;
            }
        }
    }

    private void ExecuteInsertCommand(MySqlConnection connection, string query, Reservation reservation, string formattedDate)
    {
        using (MySqlCommand command = new MySqlCommand(query, connection))
        {
            command.Parameters.AddWithValue("@matricule", reservation.Matricule);
            command.Parameters.AddWithValue("@idRoom", reservation.IdRoom);
            command.Parameters.AddWithValue("@date", formattedDate);
            command.Parameters.AddWithValue("@startTime", reservation.Slot.Start);
            command.Parameters.AddWithValue("@endTime", reservation.Slot.End);
            command.Parameters.AddWithValue("@description", reservation.Description);
            command.Parameters.AddWithValue("@numberOfPeople", reservation.NbParticipants);
            command.ExecuteNonQuery();
        }
    }

    private int GetLastInsertId(MySqlConnection connection)
    {
        using (MySqlCommand command = new MySqlCommand("SELECT LAST_INSERT_ID()", connection))
        {
            return Convert.ToInt32(command.ExecuteScalar());
        }
    }

    public IEnumerable<Reservation> LoadReservationsForToday(string idRoom, DateOnly date)
    {
        IList<Reservation> reservations = new List<Reservation>();
        using (var connection = (MySqlConnection)_connexionManager.GetOpenConnection())
        {
            string query = "SELECT * FROM reservations WHERE id_room = @idRoom AND date_start = @date";
            string formattedDate = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@idRoom", idRoom);
                command.Parameters.AddWithValue("@date", formattedDate);
                using(MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        reservations.Add(new Reservation(reader.GetString("matricule"), reader.GetString("id_room"), DateOnly.FromDateTime(reader.GetDateTime("date_start")), new Slot(TimeOnly.FromTimeSpan(reader.GetTimeSpan("start_time")), TimeOnly.FromTimeSpan(reader.GetTimeSpan("end_time"))), reader.GetString("description"), reader.GetInt32("number_of_people")));
                    }
                }
            }
        }

        return reservations;
    }
}
