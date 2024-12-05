using Mma.Client.Domains.entities;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Domains;

public class UserValidator
{
    private readonly IUserAndRoomAdo<User> _users;

    public UserValidator(IUserAndRoomAdo<User> users)
    {
        _users = users;
    }

    public bool IsExistingUser(Reservation reservation)
    {
        return _users.GetAll().Any(user => user.Matricule.Equals(reservation.Matricule));
    }
}
