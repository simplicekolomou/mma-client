using System.ComponentModel;

namespace Mma.Client.Presentations.ViewModels;

/// <summary>
/// This class represents a room view model.
/// </summary>
public class RoomViewModel : INotifyPropertyChanged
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
            if (_idRoom != value)
            {
                _idRoom = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IdRoom)));
            }
        }
    }

    /// <summary>
    /// Gets the name of the room.
    /// </summary>
    public string NameRoom
    {
        get => _nameRoom;
        private set
        {
            if (_nameRoom != value)
            {
                _nameRoom = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NameRoom)));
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

    /// <summary>
    /// This event is raised when a property value changes.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;
}
