using System.ComponentModel;

namespace Mma.Client.Presentations.ViewModels;

/// <summary>
/// This class represents a room view model.
/// </summary>
public class RoomViewModel
{
    private string _idRoom;
    private string _nameRoom;

    /// <summary>
    /// Gets or sets the ID of the room.
    /// </summary>
    public string IdRoom
    {
        get => _idRoom;
        set
        {
            if (!_idRoom.Equals(value))
            {
                _idRoom = value;
            }
        }
    }

    /// <summary>
    /// Gets the name of the room.
    /// </summary>
    public string NameRoom
    {
        get => _nameRoom;
        set
        {
            if (!_nameRoom.Equals(value))
            {
                _nameRoom = value;
            }
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RoomViewModel"/> class.
    /// </summary>
    /// <param name="idRoom">The id of room.</param>
    /// <param name="nameRoom">The name of room.</param>
    public RoomViewModel(string idRoom, string nameRoom)
    {
        _idRoom = idRoom;
        _nameRoom = nameRoom;
    }
}
