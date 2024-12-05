using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Domains;

/// <summary>
/// Cette classe représente une liste des salles de réunion dans le système.
/// </summary>
public class AllRooms : IAllRooms
{
    private readonly IEnumerable<Room> _rooms;

    /// <summary>
    /// Initialise une nouvelle instance de la classe AllRoom avec le repository.
    /// </summary>
    /// <param name="repository">Le dépôt de données pour charger les utilisateurs.</param>
    public AllRooms(IUserAndRoomAdo<Room> repository)
    {
        _rooms = repository.GetAll();
    }

    /// <summary>
    /// Cette méthode retourne la liste des salles de réunion.
    /// </summary>
    /// <returns>la liste de toutes les salles de réunion.</returns>
    public IEnumerable<Room> GetRooms()
    {
        return _rooms;
    }

    /// <summary>
    /// Obtient une salle par son identifiant.
    /// </summary>
    /// <param name="id">Le matricule de l'utilisateur.</param>
    /// <returns>La salle correspondant à l'id, ou null s'il n'est pas trouvé.</returns>
    public Room? GetRoomById(string id)
    {
        return _rooms.FirstOrDefault(r => r.IdRoom == id);
    }
}
