using System.ComponentModel;

namespace Mma.Client.Presentations.ViewModels;

/// <summary>
/// Représente le ViewModel pour une salle.
/// </summary>
public class RoomViewModel : INotifyPropertyChanged
{
    private string _idRoom;
    private string _nameRoom;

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
    /// Initialise une nouvelle instance de la classe <see cref="RoomViewModel"/>.
    /// </summary>
    /// <param name="idRoom">L'ID de la salle.</param>
    /// <param name="nameRoom">Le nom de la salle.</param>
    public RoomViewModel(string idRoom, string nameRoom)
    {
        _idRoom = idRoom;
        _nameRoom = nameRoom;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
