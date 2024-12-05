using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;
using MySql.Data.MySqlClient;

namespace Mma.Client.Infrastructures.DbStorage;

public class UserAdoImp : IUserAndRoomAdo<User>
{
    private readonly ConnexionManager _connexionManager;

    public UserAdoImp(ConnexionManager connexionManager)
    {
        _connexionManager = connexionManager;
    }

    public IEnumerable<User> GetAll()
    {
        IList<User> users = new List<User>();
        using (var connection = (MySqlConnection)_connexionManager.GetOpenConnection())
        {
            var query = "SELECT * FROM members";
            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
                using(MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new User(reader.GetString("matricule"), reader.GetString("name"), reader.GetString("email")));
                    }
                }
            }
        }

        return users;
    }

    public User? GetById(string matricule)
    {
        using (var connection = (MySqlConnection)_connexionManager.GetOpenConnection())
        {
            var query = "SELECT * FROM members WHERE matricule = @matricule";
            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@matricule", matricule);
                using(MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        return new User(reader.GetString("matricule"), reader.GetString("name"), reader.GetString("email"));
                    }
                }
            }
        }

        return null;
    }
}
