using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace Mma.Client.Presentations.ViewModels;

public class ServiceViewModel : INotifyPropertyChanged
{
    private int _idService;
    private string _description;
    private bool _isCheck;

    public bool IsCheck
    {
        get => _isCheck;
        set
        {
            if (_isCheck != value)
            {
                _isCheck = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsCheck)));
            }
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            if (_description != value)
            {
                _description = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Description)));
            }
        }
    }

    public int IdService
    {
        get => _idService;
        set
        {
            if (_idService != value)
            {
                _idService = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IdService)));
            }
        }
    }

    public ServiceViewModel(int idService, string description)
    {
        _idService = idService;
        _description = description;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
