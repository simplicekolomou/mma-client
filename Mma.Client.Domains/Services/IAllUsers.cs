using Mma.Client.Domains.entities;

namespace Mma.Client.Domains.Services;

public interface IAllUsers
{
    IEnumerable<User> GetUsers();

    User? GetUserByMatricule(string matricule);
}
