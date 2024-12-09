using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Domains;

/// <summary>
/// This class is used to get all users from the repository.
/// </summary>
public class AllUsers : IAllUsers
{
    private readonly IEnumerable<User> _users;

    public AllUsers(IUserAndRoomAdo<User> repository)
    {
        _users = repository.GetAll();
    }

    public IEnumerable<User> GetUsers()
    {
        return _users;
    }

    public User? GetUserByMatricule(string matricule)
    {
        return _users.FirstOrDefault(u => u.Matricule == matricule);
    }
}
