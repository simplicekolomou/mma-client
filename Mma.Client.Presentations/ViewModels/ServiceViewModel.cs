namespace Mma.Client.Presentations.ViewModels;

/// <summary>
/// This class represents a service view model.
/// </summary>
public class ServiceViewModel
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
            if (!_isCheck.Equals(value))
            {
                _isCheck = value;
            }
        }
    }

    /// <summary>
    /// Gets or sets the description of the service.
    /// </summary>
    public string Description
    {
        get => _description;
        set
        {
            if (!_description.Equals(value))
            {
                _description = value;
            }
        }
    }

    /// <summary>
    /// Gets or sets the ID of the service.
    /// </summary>
    public int IdService
    {
        get => _idService;
        set
        {
            if (!_idService.Equals(value))
            {
                _idService = value;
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
}
