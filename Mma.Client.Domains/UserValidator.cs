using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Domains;

public class UserValidator
{
    private readonly IAllUsers _allUsers;

    public UserValidator(IAllUsers allUsers)
    {
        _allUsers = allUsers;
    }
    
    public bool IsExistingUser(Reservation reservation)
    {
        return _allUsers.GetUsers().Any(user => user.Matricule.Equals(reservation.Matricule));
    }
}
