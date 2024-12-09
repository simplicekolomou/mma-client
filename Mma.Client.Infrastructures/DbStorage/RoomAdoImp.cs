using System.Data;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;
using MySql.Data.MySqlClient;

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
    /// <param name="providerName">The database privider name.</param>
    public RoomAdoImp(string connectionString, string providerName)
    {
        _connectionString = connectionString;
        _providerName = providerName;
    }

    public IEnumerable<Room> GetAll()
    {
        IList<Room> rooms = new List<Room>();
        using (ConnexionManager connexionManager = new ConnexionManager(_connectionString, _providerName))
        {
            using (IDbConnection connection = connexionManager.GetOpenConnection())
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
        using (ConnexionManager connexionManager = new ConnexionManager(_connectionString, _providerName))
        {
            using (IDbConnection connection = connexionManager.GetOpenConnection())
            {
                var query = "SELECT * FROM rooms WHERE id_room = @idRoom";
                using (IDbCommand command = connection.CreateCommand())
                {
                    command.CommandText = query;
                    command.Parameters.Add(new MySqlParameter("@idRoom", idRoom));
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
}
