using System.Data;

namespace Mma.Client.Domains.Ports;

/// <summary>
/// This interface is responsible for managing the connection to the database.
/// </summary>
public interface IConnectionManager: IDisposable
{
    /// <summary>
    /// This method is responsible for creating a connection to the database.
    /// </summary>
    /// <param name="providerName">The database provider name.</param>
    /// <returns>Returns the connexion to the database.</returns>
    IDbConnection CreateConnection(string providerName);

    /// <summary>
    /// This method is responsible for getting the transaction.
    /// </summary>
    /// <returns>Returns the connection transaction.</returns>
    IDbTransaction GetTransaction();

    /// <summary>
    /// This method is responsible for beginning a transaction.
    /// </summary>
    void BeginTransaction();

    /// <summary>
    /// This method is responsible for committing a transaction.
    /// </summary>
    void CommitTransaction();

    /// <summary>
    /// This method is responsible for rolling back a transaction.
    /// </summary>
    void RollbackTransaction();

    /// <summary>
    /// This method is responsible for disposing the connection and transaction.
    /// </summary>
    new void Dispose();
}
