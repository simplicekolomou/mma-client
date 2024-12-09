using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace Mma.Client.Presentations.ViewModels;

/// <summary>
/// This class represents a service view model.
/// </summary>
public class ServiceViewModel : INotifyPropertyChanged
{
    private int _idService;
    private string _description;
    private bool _isCheck;

    /// <summary>
    /// Gets or sets a value indicating whether the service is checked.
    /// </summary>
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

    /// <summary>
    /// The description of the service.
    /// </summary>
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

    /// <summary>
    /// The ID of the service.
    /// </summary>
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

    /// <summary>
    /// Initializes a new instance of the <see cref="ServiceViewModel"/> class.
    /// </summary>
    /// <param name="idService">The id of service.</param>
    /// <param name="description">The description of service.</param>
    public ServiceViewModel(int idService, string description)
    {
        _idService = idService;
        _description = description;
    }

    /// <summary>
    /// This event is raised when a property value changes.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;
}
