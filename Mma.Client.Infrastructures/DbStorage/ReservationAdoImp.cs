using System.Data;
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
    private readonly string _connectionString;
    private readonly string _prividerName;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReservationAdoImp"/> class.
    /// </summary>
    /// <param name="connectionString">The connection string.</param>
    /// <param name="providerName">The database provider name.</param>
    public ReservationAdoImp(string connectionString, string providerName)
    {
        _connectionString = connectionString;
        _prividerName = providerName;
    }

    public int AddReservation(Reservation reservation)
    {
        using (ConnexionManager connexionManager = new ConnexionManager(_connectionString, _prividerName))
        {
            using (IDbConnection connection = connexionManager.GetOpenConnection())
            {
                string query = "INSERT INTO reservations (matricule, id_room, date_start, start_time, end_time, description, number_of_people)"
                               + "VALUES (@matricule, @idRoom, @date, @startTime, @endTime, @description, @numberOfPeople)";

                string formattedDate = reservation.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                connexionManager.BeginTransaction();
                try
                {
                    ExecuteInsertCommand(connection, query, reservation, formattedDate);
                    int id = GetLastInsertId(connection);
                    connexionManager.CommitTransaction();
                    return id;
                }
                catch(MySqlException)
                {
                    connexionManager.RollbackTransaction();
                    throw;
                }
            }
        }
    }

    private void ExecuteInsertCommand(IDbConnection connection, string query, Reservation reservation, string formattedDate)
    {
        using (IDbCommand command = connection.CreateCommand())
        {
            command.CommandText = query;
            command.Parameters.Add(new MySqlParameter("@matricule", reservation.Matricule));
            command.Parameters.Add(new MySqlParameter("@idRoom", reservation.IdRoom));
            command.Parameters.Add(new MySqlParameter("@date", formattedDate));
            command.Parameters.Add(new MySqlParameter("@startTime", reservation.Slot.Start));
            command.Parameters.Add(new MySqlParameter("@endTime", reservation.Slot.End));
            command.Parameters.Add(new MySqlParameter("@description", reservation.Description));
            command.Parameters.Add(new MySqlParameter("@numberOfPeople", reservation.NbParticipants));
            command.ExecuteNonQuery();
        }
    }

    private int GetLastInsertId(IDbConnection connection)
    {
        string query = "SELECT LAST_INSERT_ID()";
        using (IDbCommand command = connection.CreateCommand())
        {
            command.CommandText = query;
            return Convert.ToInt32(command.ExecuteScalar());
        }
    }

    public IEnumerable<Reservation> LoadReservationsForToday(string idRoom, DateOnly date)
    {
        IList<Reservation> reservations = new List<Reservation>();
        using (ConnexionManager connexionManager = new ConnexionManager(_connectionString, _prividerName))
        {
            using (IDbConnection connection = connexionManager.GetOpenConnection())
            {
                string query = "SELECT * FROM reservations WHERE id_room = @idRoom AND date_start = @date";
                string formattedDate = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                using (IDbCommand command = connection.CreateCommand())
                {
                    command.CommandText = query;
                    command.Parameters.Add(new MySqlParameter("@idRoom", idRoom));
                    command.Parameters.Add(new MySqlParameter("@date", formattedDate));
                    using(IDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            reservations.Add(new Reservation(reader.GetString(reader.GetOrdinal("id_room")), reader.GetString(reader.GetOrdinal("matricule")), DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("date_start"))),
                                new Slot(TimeOnly.FromTimeSpan((TimeSpan)reader["start_time"]), TimeOnly.FromTimeSpan((TimeSpan)reader["end_time"])),
                                reader.GetString(reader.GetOrdinal("description")), reader.GetInt32(reader.GetOrdinal("number_of_people"))));
                        }
                    }
                }
            }
        }

        return reservations;
    }
}
