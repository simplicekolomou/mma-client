using Mma.Client.Domains;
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
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idReservation", services.Keys);
                    command.Parameters.AddWithValue("@idService", services.Values);
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {
                _connexionManager.RollbackTransaction();
            }
        }
    }

    public IEnumerable<ReservationService> GetReservationServices()
    {
        return new List<ReservationService>();
    }
}
