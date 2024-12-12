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
    private readonly string _providerName;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReservationAdoImp"/> class.
    /// </summary>
    /// <param name="connectionString">The connection string.</param>
    /// <param name="providerName">The database provider name.</param>
    public ReservationAdoImp(string connectionString, string providerName)
    {
        _connectionString = connectionString;
        _providerName = providerName;
    }

    public int AddReservation(Reservation reservation)
    {
        using (ConnectionManager connectionManager = new ConnectionManager(_connectionString))
        {
            using (IDbConnection connection = connectionManager.CreateConnection(_providerName))
            {
                string query = "INSERT INTO reservations (matricule, id_room, date_start, start_time, end_time, description, number_of_people)"
                               + " VALUES (@matricule, @idRoom, @date, @startTime, @endTime, @description, @numberOfPeople)";

                string formattedDate = reservation.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

                try
                {
                    connectionManager.BeginTransaction();
                    ExecuteInsertCommand(connection, query, reservation, formattedDate);
                    int id = GetLastInsertId(connection, _providerName);
                    connectionManager.CommitTransaction();
                    return id;
                }
                catch (MySqlException)
                {
                    connectionManager.RollbackTransaction();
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
            AddParameters(command, "@matricule", reservation.Matricule);
            AddParameters(command, "@idRoom", reservation.IdRoom);
            AddParameters(command, "@date", formattedDate);
            AddParameters(command, "@startTime", reservation.Slot.Start.ToString());
            AddParameters(command, "@endTime", reservation.Slot.End.ToString());
            AddParameters(command, "@description", reservation.Description);
            AddParameters(command, "@numberOfPeople", reservation.NbParticipants.ToString());
            command.ExecuteNonQuery();
        }
    }

    private int GetLastInsertId(IDbConnection connection, string providerName)
    {
        string query = providerName switch
        {
            "System.Data.SQLite" => "SELECT LAST_INSERT_ROWID()",
            "MySql.Data.MySqlClient" => "SELECT LAST_INSERT_ID()",
            _=> string.Empty
        };

        using (IDbCommand command = connection.CreateCommand())
        {
            command.CommandText = query;
            return Convert.ToInt32(command.ExecuteScalar());
        }
    }

    public IEnumerable<Reservation> LoadReservationsForToday(string idRoom, DateOnly date)
    {
        IList<Reservation> reservations;
        using (IConnectionManager connectionManager = new ConnectionManager(_connectionString))
        {
            using (IDbConnection connection = connectionManager.CreateConnection(_providerName))
            {
                string query = "SELECT * FROM reservations WHERE id_room = @idRoom AND date_start = @date";
                string formattedDate = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                using (IDbCommand command = connection.CreateCommand())
                {
                    command.CommandText = query;
                    AddParameters(command, "@idRoom", idRoom);
                    AddParameters(command, "@date", formattedDate);
                    reservations = ReadReservations(command);
                }
            }
        }

        return reservations;
    }

    private IList<Reservation> ReadReservations(IDbCommand command)
    {
        IList<Reservation> reservations = new List<Reservation>();
        using (IDataReader reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                reservations.Add(MapReservation(reader));
            }
        }

        return reservations;
    }

    private Reservation MapReservation(IDataReader reader)
    {
        return new Reservation(
            reader.GetString(reader.GetOrdinal("id_room")),
            reader.GetString(reader.GetOrdinal("matricule")),
            DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("date_start"))),
            new Slot(
                TimeOnly.TryParse(reader["start_time"].ToString(), out TimeOnly startTime) ? startTime : TimeOnly.MinValue,
                TimeOnly.TryParse(reader["end_time"].ToString(), out TimeOnly endTime) ? endTime : TimeOnly.MinValue),
            reader.GetString(reader.GetOrdinal("description")),
            reader.GetInt32(reader.GetOrdinal("number_of_people")));
    }

    private void AddParameters(IDbCommand command, string parameterName, string value)
    {
        IDbDataParameter parameter = command.CreateParameter();
        parameter.ParameterName = parameterName;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
}
