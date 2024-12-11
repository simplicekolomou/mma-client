using System.Data;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;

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
    /// <param name="providerName">The database provider name.</param>
    public ServiceAdoImp(string connectionString, string providerName)
    {
        _connectionString = connectionString;
        _providerName = providerName;
    }

    public IDictionary<int, string> GetAll()
    {
        IDictionary<int, string> services = new Dictionary<int, string>();
        using (IConnectionManager connectionManager = new ConnectionManager(_connectionString))
        {
            using (IDbConnection? connection = connectionManager.CreateConnection(_providerName))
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
        using (IConnectionManager connectionManager = new ConnectionManager(_connectionString))
        {
            using (IDbConnection? connection = connectionManager.CreateConnection(_providerName))
            {
                var query = "SELECT * FROM services WHERE id = @id";
                using (IDbCommand command = connection.CreateCommand())
                {
                    command.CommandText = query;
                    AddParameters(command, "@id", id.ToString());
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

    private void AddParameters(IDbCommand command, string parameterName, string value)
    {
        // Créez un paramètre générique qui utilise l'interface IDbDataParameter
        IDbDataParameter parameter = command.CreateParameter();
        parameter.ParameterName = parameterName;
        parameter.Value = value;

        command.Parameters.Add(parameter);
    }
}
