using System.Data;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Infrastructures.DbStorage;

/// <summary>
/// This class is responsible for managing the relationship between reservations and services in the database.
/// </summary>
public class ReservationAndServiceAdoImp : IReservationAndServiceAdo
{
    private readonly IDbConnection _connection;
    private readonly IConnectionManager _connectionManager;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReservationAndServiceAdoImp"/> class.
    /// </summary>
    /// <param name="connection">The database connection.</param>
    /// <param name="connectionManager">The connection manager.</param>
    public ReservationAndServiceAdoImp(IDbConnection connection, IConnectionManager connectionManager)
    {
        _connection = connection;
        _connectionManager = connectionManager;
    }

    public void AddReservationServices(IDictionary<int, IList<int>> services)
    {
        string query = "INSERT INTO reservations_services (id_reservation, id_service) VALUES (@idReservation, @idService)";
        foreach (var serviceId in services.Values.SelectMany(s => s))
        {
            using (IDbCommand command = _connection.CreateCommand())
            {
                command.Transaction = _connectionManager.GetTransaction();
                command.CommandText = query;
                AddParameters(command, "@idReservation", services.Keys.First().ToString());
                AddParameters(command, "@idService", serviceId.ToString());
                command.ExecuteNonQuery();
            }
        }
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
