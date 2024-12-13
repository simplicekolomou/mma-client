using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using Mma.Client.Domains.Ports;
using Mma.Client.Infrastructures.DbStorage;

namespace Mma.Client.Infrastructures.Tests.DbStorage;

public class SqliteConnectionManager : IConnectionManager
{
    private readonly string _connectionString;
    private IDbConnection? _connection;
    private IDbTransaction? _transaction;

    /// <summary>
    /// Initializes a new instance of the <see cref="SqliteConnectionManager"/> class.
    /// </summary>
    /// <param name="connectionString">Optional connection string (overrides default).</param>
    public SqliteConnectionManager(string? connectionString = null)
    {
        var dbPath = Path.Combine("Resources", "DbTest", "dbTest.sqlite");
        _connectionString = connectionString ?? $"Data Source={dbPath};Version=3;";
        DbProviderFactories.RegisterFactory("System.Data.SQLite", SQLiteFactory.Instance);
    }

    /// <summary>
    /// Creates and opens a database connection.
    /// </summary>
    /// <param name="providerName">The provider name, e.g., "System.Data.SQLite".</param>
    /// <returns>An open database connection.</returns>
    public IDbConnection CreateConnection(string providerName)
    {
        DbProviderFactory factory = DbProviderFactories.GetFactory(providerName);
        IDbConnection? connection = factory.CreateConnection();

        if (connection == null)
        {
            throw new InvalidOperationException("Failed to create a connection.");
        }

        connection.ConnectionString = _connectionString;
        connection.Open();

        return connection;
    }

    public IDbTransaction GetTransaction()
    {
        return _transaction ?? throw new InvalidOperationException("Transaction is not started.");
    }

    /// <summary>
    /// Begins a new database transaction.
    /// </summary>
    public void BeginTransaction()
    {
        if (_connection == null)
        {
            _connection = CreateConnection("System.Data.SQLite");
        }

        if (_transaction == null)
        {
            _transaction = _connection.BeginTransaction();
        }
    }

    /// <summary>
    /// Commits the current transaction.
    /// </summary>
    public void CommitTransaction()
    {
        _transaction?.Commit();
        _transaction?.Dispose();
        _transaction = null;
    }

    /// <summary>
    /// Rolls back the current transaction.
    /// </summary>
    public void RollbackTransaction()
    {
        _transaction?.Rollback();
        _transaction?.Dispose();
        _transaction = null;
    }

    /// <summary>
    /// Disposes of the connection and transaction.
    /// </summary>
    public void Dispose()
    {
        _transaction?.Dispose();
        _transaction = null;

        _connection?.Dispose();
        _connection = null;
    }
}
