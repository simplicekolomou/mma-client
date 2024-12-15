using System.Data;
using System.Data.Common;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Infrastructures.DbStorage;

/// <summary>
/// This class is responsible for managing the connection to the database.
/// </summary>
public sealed class ConnectionManager : IConnectionManager
{
    private string _connectionString;
    private IDbConnection _connection;
    private IDbTransaction? _transaction;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConnectionManager"/> class.
    /// </summary>
    /// <param name="connectionString">The connection string.</param>
    public ConnectionManager(string connectionString)
    {
        DbProviderFactories.RegisterFactory("MySql.Data.MySqlClient", MySql.Data.MySqlClient.MySqlClientFactory.Instance);
        _connectionString = connectionString;
    }

    public IDbConnection CreateConnection(string providerName)
    {
        DbProviderFactory factory = DbProviderFactories.GetFactory(providerName);

        if (_connection != null)
        {
            _connection.Dispose();
        }

        _connection = factory.CreateConnection();
        if (_connection == null)
        {
            throw new InvalidOperationException("Failed to create a connection.");
        }

        _connection.ConnectionString = _connectionString;
        _connection.Open();

        return _connection;
    }

    public IDbTransaction GetTransaction()
    {
        return _transaction ?? throw new InvalidOperationException("Transaction is not started.");
    }

    public void BeginTransaction()
    {
        if (_connection.State != ConnectionState.Open)
        {
            throw new InvalidOperationException("The connection is not open.");
        }

        _transaction?.Dispose();
        _transaction = _connection.BeginTransaction();
    }

    public void CommitTransaction()
    {
        _transaction?.Commit();
    }

    public void RollbackTransaction()
    {
        if (_transaction != null && _transaction.Connection != null)
        {
            _transaction.Rollback();
            _transaction.Dispose();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _connection.Dispose();
    }
}
