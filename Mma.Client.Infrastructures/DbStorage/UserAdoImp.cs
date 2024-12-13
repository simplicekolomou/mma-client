using System.Data;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Infrastructures.DbStorage;

/// <summary>
/// This class is responsible for managing the user data in the database.
/// </summary>
public class UserAdoImp : IUserAndRoomAdo<User>
{
    private readonly IDbConnection _connection;

    /// <summary>
    /// Initializes a new instance of the <see cref="UserAdoImp"/> class.
    /// </summary>
    /// <param name="connectionString">The connection string.</param>
    /// <param name="providerName">The database provider name.</param>
    public UserAdoImp(IDbConnection connection)
    {
        _connection = connection;
    }

    public IEnumerable<User> GetAll()
    {
        IList<User> users = new List<User>();
        var query = "SELECT * FROM members";
        using (IDbCommand command = _connection.CreateCommand())
        {
            command.CommandText = query;
            using(IDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    users.Add(new User(reader.GetString(reader.GetOrdinal("matricule")), $"{reader.GetString(reader.GetOrdinal("first_name"))} {reader.GetString(reader.GetOrdinal("last_name"))}", reader.GetString(reader.GetOrdinal("email"))));
                }
            }
        }

        return users;
    }

    public User? GetById(string matricule)
    {
        var query = "SELECT * FROM members WHERE matricule = @matricule";
        using (IDbCommand command = _connection.CreateCommand())
        {
            command.CommandText = query;
            AddParameters(command, "@matricule", matricule);
            using(IDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    return new User(reader.GetString(reader.GetOrdinal("matricule")), $"{reader.GetString(reader.GetOrdinal("first_name"))} {reader.GetString(reader.GetOrdinal("last_name"))}", reader.GetString(reader.GetOrdinal("email")));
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
