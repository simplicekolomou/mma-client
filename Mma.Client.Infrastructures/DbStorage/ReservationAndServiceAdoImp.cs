using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;
using MySql.Data.MySqlClient;

namespace Mma.Client.Infrastructures.DbStorage;

public class ReservationAndServiceAdoImp : IReservationAndServiceAdo
{
    private readonly ConnexionManager _connexionManager;

    public ReservationAndServiceAdoImp(ConnexionManager connexionManager)
    {
        _connexionManager = connexionManager;
    }

    public void AddReservationServices(IDictionary<int, IList<int>> services)
    {
        using (var connection = (MySqlConnection)_connexionManager.GetOpenConnection())
        {
            string query = "INSERT INTO reservations_services (id_reservation, id_service) VALUES (@idReservation, @idService)";

            _connexionManager.BeginTransaction();
            try
            {
                foreach (var serviceId in services.Values.SelectMany(s => s))
                {
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@idReservation", services.Keys.First());
                        command.Parameters.AddWithValue("@idService", serviceId);
                        command.ExecuteNonQuery();
                    }
                }

                _connexionManager.CommitTransaction();
            }
            catch (MySqlException e)
            {
                _connexionManager.RollbackTransaction();
                throw;
            }
        }
    }

    public IList<Service> GetReservationServices(int idReservation)
    {
        IList<Service> services = new List<Service>();
        using (var connection = (MySqlConnection)_connexionManager.GetOpenConnection())
        {
            string query = "SELECT * FROM services";
            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        services.Add(new Service(reader.GetInt32("id"), reader.GetString("description")));
                    }
                }
            }
        }
        return services;
    }
}
