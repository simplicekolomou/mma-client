using System.Data;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;
using MySql.Data.MySqlClient;

namespace Mma.Client.Infrastructures.DbStorage;

/// <summary>
/// This class is responsible for managing the relationship between reservations and services in the database.
/// </summary>
public class ReservationAndServiceAdoImp : IReservationAndServiceAdo
{
    private readonly string _connectionString;
    private readonly string _providerName;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReservationAndServiceAdoImp"/> class.
    /// </summary>
    /// <param name="connectionString">The connection string.</param>
    /// <param name="providerName">The database privider name.</param>
    public ReservationAndServiceAdoImp(string connectionString, string providerName)
    {
        _connectionString = connectionString;
        _providerName = providerName;
    }

    public void AddReservationServices(IDictionary<int, IList<int>> services)
    {
        using (ConnexionManager connexionManager = new ConnexionManager(_connectionString, _providerName))
        {
            using (IDbConnection connection = connexionManager.GetOpenConnection())
            {
                string query = "INSERT INTO reservations_services (id_reservation, id_service) VALUES (@idReservation, @idService)";

                connexionManager.BeginTransaction();
                try
                {
                    foreach (var serviceId in services.Values.SelectMany(s => s))
                    {
                        using (IDbCommand command = connection.CreateCommand())
                        {
                            command.CommandText = query;
                            command.Parameters.Add(new MySqlParameter("@idReservation", services.Keys.First()));
                            command.Parameters.Add(new MySqlParameter("@idService", serviceId));
                            command.ExecuteNonQuery();
                        }
                    }

                    connexionManager.CommitTransaction();
                }
                catch (MySqlException)
                {
                    connexionManager.RollbackTransaction();
                    throw;
                }
            }
        }
    }

    public IList<Service> GetReservationServices(int idReservation)
    {
        IList<Service> services = new List<Service>();
        using (ConnexionManager connexionManager = new ConnexionManager(_connectionString, _providerName))
        {
            using (IDbConnection connection = connexionManager.GetOpenConnection())
            {
                string query = "SELECT * FROM services";
                using (IDbCommand command = connection.CreateCommand())
                {
                    command.CommandText = query;
                    using (IDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            services.Add(new Service(reader.GetInt32(reader.GetOrdinal("id")), reader.GetString(reader.GetOrdinal("description"))));
                        }
                    }
                }
            }
        }

        return services;
    }
}
