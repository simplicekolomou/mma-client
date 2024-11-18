using Mma.Client.Domains.entities;
using Mma.Client.Domains.Services;

namespace Mma.Client.Domains;

/// <summary>
/// Cette classe représente une liste des utilisateurs dans le système.
/// </summary>
public class AllUsers : IAllUsers
{
    private readonly IEnumerable<User> _users;

    /// <summary>
    /// Initialise une nouvelle instance de la classe AllUsers avec le repository.
    /// </summary>
    /// <param name="repository">Le dépôt de données pour charger les utilisateurs.</param>
    public AllUsers(ICsvRepository<User> repository)
    {
        _users = repository.Load();
    }

    public IEnumerable<User> GetUsers()
    {
        return _users;
    }

    /// <summary>
    /// Obtient un utilisateur par son matricule.
    /// </summary>
    /// <param name="matricule">Le matricule de l'utilisateur.</param>
    /// <returns>L'utilisateur correspondant au matricule, ou null s'il n'est pas trouvé.</returns>
    public User? GetUserByMatricule(string matricule)
    {
        return _users.FirstOrDefault(u => u.Matricule == matricule);
    }
}
