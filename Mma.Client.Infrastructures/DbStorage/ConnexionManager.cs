using System.Data;
using MySql.Data.MySqlClient;

namespace Mma.Client.Infrastructures.DbStorage;

public class ConnexionManager : IDisposable
{
    private readonly string _connectionString;
    private IDbConnection _connection;
    private IDbTransaction _transaction;

    public ConnexionManager(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IDbConnection GetOpenConnection()
    {
        if (_connection.State == ConnectionState.Closed)
        {
            _connection = new MySqlConnection(_connectionString);
            _connection.Open();
        }

        return _connection;
    }

    public IDbTransaction BeginTransaction()
    {
        if (_connection.State == ConnectionState.Closed)
        {
            GetOpenConnection();
        }

        _transaction = _connection.BeginTransaction();
        return _transaction;
    }

    public void CommitTransaction()
    {
        _transaction?.Commit();
        _transaction = null;
    }

    public void RollbackTransaction()
    {
        _transaction?.Rollback();
        _transaction = null;
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _connection?.Dispose();
    }
}
