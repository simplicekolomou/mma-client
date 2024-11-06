using Mma.Client.Domains.entities;
using Mma.Client.Domains.Services;

namespace Mma.Client.Domains;

public class AllUsers : IAllUsers
{
    private readonly IEnumerable<User> _users;
    private readonly ICsvRepository<User> _repository;

    public AllUsers(ICsvRepository<User> repository)
    {
        _repository = repository;
        _users = _repository.Load();
    }

    public IEnumerable<User> GetUsers()
    {
        return _users;
    }

    public User GetUserByMatricule(string matricule)
    {
        return _users.FirstOrDefault(u => u.Matricule == matricule)!;
    }
}
