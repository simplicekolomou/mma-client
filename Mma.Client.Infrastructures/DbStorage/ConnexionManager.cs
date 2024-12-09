using System.Data;
using MySql.Data.MySqlClient;

namespace Mma.Client.Infrastructures.DbStorage;

/// <summary>
/// This class is responsible for managing the connection to the database.
/// </summary>
public sealed class ConnexionManager : IDisposable
{
    private string _connectionString;
    private IDbConnection _connection;
    private IDbTransaction? _transaction;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConnexionManager"/> class.
    /// </summary>
    /// <param name="connectionString">The connection string.</param>
    public ConnexionManager(string connectionString)
    {
        _connectionString = connectionString;
    }

    /// <summary>
    /// This method is responsible for crate and opening a connection to the database.
    /// </summary>
    /// <returns>Returns the opening connection.</returns>
    public IDbConnection GetOpenConnection()
    {
        _connection.Dispose();
        _connection = new MySqlConnection(_connectionString);
        _connection.Open();

        return _connection;
    }

    /// <summary>
    /// This method is responsible for bening a transaction.
    /// </summary>
    public void BeginTransaction()
    {
        if (_connection.State == ConnectionState.Closed)
        {
            GetOpenConnection();
        }

        _transaction = _connection.BeginTransaction();
    }

    /// <summary>
    /// This method is responsible for commiting a transaction.
    /// </summary>
    public void CommitTransaction()
    {
        _transaction?.Commit();
        _transaction = null;
    }

    /// <summary>
    /// This method is responsible for rollback a transaction.
    /// </summary>
    public void RollbackTransaction()
    {
        _transaction?.Rollback();
        _transaction = null;
    }

    /// <summary>
    /// This method is responsible for disposing the connection and transaction.
    /// </summary>
    public void Dispose()
    {
        _transaction?.Dispose();
        _connection.Dispose();
    }
}
