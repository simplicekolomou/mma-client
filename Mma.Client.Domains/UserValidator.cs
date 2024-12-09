using Mma.Client.Domains.entities;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Domains;

/// <summary>
/// This class is responsible for validating the user.
/// </summary>
public class UserValidator
{
    private readonly IUserAndRoomAdo<User> _users;

    /// <summary>
    /// Initializes a new instance of the <see cref="UserValidator"/> class.
    /// </summary>
    /// Constructor.
    /// <param name="users">The user ado.</param>
    public UserValidator(IUserAndRoomAdo<User> users)
    {
        _users = users;
    }

    /// <summary>
    /// This method is responsible for validating the user.
    /// </summary>
    /// <param name="reservation">The reservation for which the user is validated.</param>
    /// <returns>Returns true if the user exists, false otherwise.</returns>
    public bool IsExistingUser(Reservation reservation)
    {
        return _users.GetAll().Any(user => user.Matricule.Equals(reservation.Matricule));
    }
}
