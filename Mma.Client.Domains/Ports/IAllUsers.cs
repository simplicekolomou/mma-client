using Mma.Client.Domains.entities;

namespace Mma.Client.Domains.Ports;

/// <summary>
/// This interface is used to get all users from the database.
/// </summary>
public interface IAllUsers
{
    /// <summary>
    /// This method is used to get all users from the database.
    /// </summary>
    /// <returns>The list of all users or empty list if no user found.</returns>
    IEnumerable<User> GetUsers();

    /// <summary>
    /// This method is used to get a user by its matricule.
    /// </summary>
    /// <param name="matricule">The user's id searched.</param>
    /// <returns>A user if exists or null otherwise.</returns>
    User? GetUserByMatricule(string matricule);
}
