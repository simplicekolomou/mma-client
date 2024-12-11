using System.Data;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Infrastructures.DbStorage;

/// <summary>
/// This class is responsible for managing the rooms in the database.
/// </summary>
public class RoomAdoImp : IUserAndRoomAdo<Room>
{
    private readonly string _connectionString;
    private readonly string _providerName;

    /// <summary>
    /// Initializes a new instance of the <see cref="RoomAdoImp"/> class.
    /// </summary>
    /// <param name="connectionString">The connection string.</param>
    /// <param name="providerName">The database provider name.</param>
    public RoomAdoImp(string connectionString, string providerName)
    {
        _connectionString = connectionString;
        _providerName = providerName;
    }

    public IEnumerable<Room> GetAll()
    {
        IList<Room> rooms = new List<Room>();
        using (IConnectionManager connectionManager = new ConnectionManager(_connectionString))
        {
            using (IDbConnection? connection = connectionManager.CreateConnection(_providerName))
            {
                var query = "SELECT * FROM rooms";
                using (IDbCommand command = connection.CreateCommand())
                {
                    command.CommandText = query;
                    using(IDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            rooms.Add(new Room(reader.GetString(reader.GetOrdinal("id_room")), reader.GetString(reader.GetOrdinal("name")), reader.GetInt32(reader.GetOrdinal("capacity"))));
                        }
                    }
                }
            }
        }

        return rooms;
    }

    public Room? GetById(string idRoom)
    {
        using (IConnectionManager connectionManager = new ConnectionManager(_connectionString))
        {
            using (IDbConnection? connection = connectionManager.CreateConnection(_providerName))
            {
                var query = "SELECT * FROM rooms WHERE id_room = @idRoom";
                using (IDbCommand command = connection.CreateCommand())
                {
                    command.CommandText = query;
                    AddParameters(command, "@idRoom", idRoom);
                    using(IDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            return new Room(reader.GetString(reader.GetOrdinal("id_room")), reader.GetString(reader.GetOrdinal("name")), reader.GetInt32(reader.GetOrdinal("capacity")));
                        }
                    }
                }
            }
        }

        return null;
    }

    private void AddParameters(IDbCommand command, string parameterName, string value)
    {
        IDbDataParameter parameter = command.CreateParameter();
        parameter.ParameterName = parameterName;
        parameter.Value = value;

        command.Parameters.Add(parameter);
    }
}
