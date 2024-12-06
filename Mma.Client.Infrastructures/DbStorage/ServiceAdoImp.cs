using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;
using MySql.Data.MySqlClient;

namespace Mma.Client.Infrastructures.DbStorage;

public class ServiceAdoImp : IServiceAdo
{
    private readonly ConnexionManager _connexionManager;

    public ServiceAdoImp(ConnexionManager connexionManager)
    {
        _connexionManager = connexionManager;
    }

    public IDictionary<int, string> GetAll()
    {
        IDictionary<int, string> services = new Dictionary<int, string>();
        using (var connection = (MySqlConnection)_connexionManager.GetOpenConnection())
        {
            var query = "SELECT * FROM services";
            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
                using(MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        services.Add(reader.GetInt32("id"), reader.GetString("description"));
                    }
                }
            }
        }

        return services;
    }

    public Service? GetById(int id)
    {
        using (var connection = (MySqlConnection)_connexionManager.GetOpenConnection())
        {
            var query = "SELECT * FROM members WHERE id = @id";
            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                using(MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        return new Service(reader.GetInt32("id"), reader.GetString("description"));
                    }
                }
            }
        }

        return null;
    }
}
