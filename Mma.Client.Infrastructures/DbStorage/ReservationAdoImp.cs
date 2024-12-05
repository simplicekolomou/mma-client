using Mma.Client.Domains;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;
using MySql.Data.MySqlClient;

namespace Mma.Client.Infrastructures.DbStorage;

public class ReservationAdoImp : IReservationAdo
{
    private readonly ConnexionManager _connexionManager;

    public ReservationAdoImp(ConnexionManager connexionManager)
    {
        _connexionManager = connexionManager;
    }

    public long AddREservation(Reservation reservation)
    {
        using (var connection = (MySqlConnection)_connexionManager.GetOpenConnection())
        {
            string query = "INSERT INTO reservations (matricule, id_room, date_start, start_time, end_time, description, number_of_people)"
                           + "VALUES (@matricule, @idRoom, @date, @startTime, @endTime, @description, @numberOfPeople) LAST_INSERT_ID()";

            _connexionManager.BeginTransaction();
            try
            {
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@matricule", reservation.Matricule);
                    command.Parameters.AddWithValue("@idRoom", reservation.IdRoom);
                    command.Parameters.AddWithValue("@date", reservation.Date);
                    command.Parameters.AddWithValue("@startTime", reservation.Slot.Start);
                    command.Parameters.AddWithValue("@endTime", reservation.Slot.End);
                    command.Parameters.AddWithValue("@description", reservation.Description);
                    command.Parameters.AddWithValue("@numberOfPeople", reservation.NbParticipants);
                    long id = (long)command.ExecuteScalar();
                    _connexionManager.CommitTransaction();
                    return id;
                }
            }
            catch(Exception e)
            {
                _connexionManager.RollbackTransaction();
            }
        }

        return -1;
    }

    public IEnumerable<Reservation> LoadReservationsForToday(string idRoom, DateOnly date)
    {
        IList<Reservation> reservations = new List<Reservation>();
        using (var connection = (MySqlConnection)_connexionManager.GetOpenConnection())
        {
            var query = "SELECT * FROM reservations WHERE id_room = @idRoom AND date_start = @date";
            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@idRoom", idRoom);
                command.Parameters.AddWithValue("@date", date);
                using(MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        reservations.Add(new Reservation(reader.GetString("matricule"), reader.GetString("id_room"), DateOnly.FromDateTime(reader.GetDateTime("date_start")), new Slot(TimeOnly.FromDateTime(reader.GetDateTime("start_time")), TimeOnly.FromDateTime(reader.GetDateTime("end_time"))), reader.GetString("description"), reader.GetInt32("number_of_people")));
                    }
                }
            }
        }

        return reservations;
    }
}
