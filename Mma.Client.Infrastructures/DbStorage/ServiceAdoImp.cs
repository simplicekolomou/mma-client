using System.Data;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;
using MySql.Data.MySqlClient;

namespace Mma.Client.Infrastructures.DbStorage;

/// <summary>
/// This class is responsible for managing the services in the database.
/// </summary>
public class ServiceAdoImp : IServiceAdo
{
    private readonly string _connectionString;
    private readonly string _providerName;

    /// <summary>
    /// Initializes a new instance of the <see cref="ServiceAdoImp"/> class.
    /// </summary>
    /// <param name="connectionString">The connection string.</param>
    /// <param name="providerName">The data base privider name.</param>
    public ServiceAdoImp(string connectionString, string providerName)
    {
        _connectionString = connectionString;
        _providerName = providerName;
    }

    public IDictionary<int, string> GetAll()
    {
        IDictionary<int, string> services = new Dictionary<int, string>();
        using (ConnexionManager connexionManager = new ConnexionManager(_connectionString, _providerName))
        {
            using (IDbConnection connection = connexionManager.GetOpenConnection())
            {
                var query = "SELECT * FROM services";
                using (IDbCommand command = connection.CreateCommand())
                {
                    command.CommandText = query;
                    using(IDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            services.Add(reader.GetInt32(reader.GetOrdinal("id")), reader.GetString(reader.GetOrdinal("description")));
                        }
                    }
                }
            }
        }

        return services;
    }

    public Service? GetById(int id)
    {
        using (ConnexionManager connexionManager = new ConnexionManager(_connectionString, _providerName))
        {
            using (IDbConnection connection = connexionManager.GetOpenConnection())
            {
                var query = "SELECT * FROM members WHERE id = @id";
                using (IDbCommand command = connection.CreateCommand())
                {
                    command.CommandText = query;
                    command.Parameters.Add(new MySqlParameter("@id", id));
                    using(IDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            return new Service(reader.GetInt32(reader.GetOrdinal("id")), reader.GetString(reader.GetOrdinal("description")));
                        }
                    }
                }
            }
        }

        return null;
    }
}
