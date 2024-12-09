using System.Data;
using System.Data.Common;
using System.Data.SQLite;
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
    private string _dbProviderName;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConnexionManager"/> class.
    /// </summary>
    /// <param name="connectionString">The connection string.</param>
    /// <param name="dbProviderName">The database provider.</param>
    public ConnexionManager(string connectionString, string dbProviderName)
    {
        _connectionString = connectionString;
        _dbProviderName = dbProviderName;
        if (_dbProviderName == "MySql.Data.MySqlClient")
        {
            DbProviderFactories.RegisterFactory(_dbProviderName, MySqlClientFactory.Instance);
        }
        else if (_dbProviderName == "System.Data.SQLite")
        {
            DbProviderFactories.RegisterFactory(_dbProviderName, SQLiteFactory.Instance);
        }
    }

    /// <summary>
    /// This method is responsible for creating and opening a connection to the database.
    /// </summary>
    /// <returns>Returns the open connection.</returns>
    public IDbConnection GetOpenConnection()
    {
        DbProviderFactory factory = DbProviderFactories.GetFactory(_dbProviderName);
        _connection = factory.CreateConnection();
        _connection!.ConnectionString = _connectionString;
        _connection.Open();

        return _connection;
    }

    /// <summary>
    /// This method is responsible for beginning a transaction.
    /// </summary>
    public void BeginTransaction()
    {
        if (_connection.State == ConnectionState.Closed)
        {
            GetOpenConnection();
        }

        if (_transaction == null)
        {
            _transaction = _connection.BeginTransaction();
        }
    }

    /// <summary>
    /// This method is responsible for committing a transaction.
    /// </summary>
    public void CommitTransaction()
    {
        _transaction?.Commit();
        _transaction?.Dispose();
        _transaction = null;
    }

    /// <summary>
    /// This method is responsible for rolling back a transaction.
    /// </summary>
    public void RollbackTransaction()
    {
        _transaction?.Rollback();
        _transaction?.Dispose();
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
