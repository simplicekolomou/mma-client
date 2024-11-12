using System.ComponentModel;

namespace Mma.Client.Presentations.ViewModels;

public class RoomViewModel : INotifyPropertyChanged
{
    private readonly string _idRoom;
    private readonly string _nameRoom;

    public string IdRoom
    {
        get => _idRoom;
        set => IdRoom = value;
    }

    public string NameRoom => _nameRoom;

    public RoomViewModel(string idRoom, string nameRoom)
    {
        _idRoom = idRoom;
        _nameRoom = nameRoom;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
