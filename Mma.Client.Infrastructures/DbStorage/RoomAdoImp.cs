using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;
using MySql.Data.MySqlClient;

namespace Mma.Client.Infrastructures.DbStorage;

/// <summary>
/// This class is responsible for managing the rooms in the database.
/// </summary>
public class RoomAdoImp : IUserAndRoomAdo<Room>
{
    private readonly ConnexionManager _connexionManager;

    /// <summary>
    /// Initializes a new instance of the <see cref="RoomAdoImp"/> class.
    /// </summary>
    /// <param name="connexionManager">The connection manager.</param>
    public RoomAdoImp(ConnexionManager connexionManager)
    {
        _connexionManager = connexionManager;
    }

    public IEnumerable<Room> GetAll()
    {
        IList<Room> rooms = new List<Room>();
        using (var connection = (MySqlConnection)_connexionManager.GetOpenConnection())
        {
            var query = "SELECT * FROM rooms";
            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
                using(MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        rooms.Add(new Room(reader.GetString("id_room"), reader.GetString("name"), reader.GetInt32("capacity")));
                    }
                }
            }
        }

        return rooms;
    }

    public Room? GetById(string idRoom)
    {
        using (var connection = (MySqlConnection)_connexionManager.GetOpenConnection())
        {
            var query = "SELECT * FROM rooms WHERE id_room = @idRoom";
            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@idRoom", idRoom);
                using(MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        return new Room(reader.GetString("id_room"), reader.GetString("name"), reader.GetInt32("capacity"));
                    }
                }
            }
        }

        return null;
    }
}
