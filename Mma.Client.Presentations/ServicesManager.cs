using Mma.Client.Domains.Ports;
using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations;

/// <summary>
/// This class is responsible for managing the services.
/// </summary>
public class ServicesManager
{
    private readonly IMainView _view;
    private readonly IServiceAdo _serviceAdo;

    /// <summary>
    /// Initializes a new instance of the <see cref="ServicesManager"/> class.
    /// </summary>
    /// <param name="view">The main view.</param>
    /// <param name="serviceAdo">The service's ado.</param>
    public ServicesManager(IMainView view, IServiceAdo serviceAdo)
    {
        _view = view;
        _serviceAdo = serviceAdo;
    }

    /// <summary>
    /// This method loads the services.
    /// </summary>
    public void LoadServices()
    {
        var services = _serviceAdo.GetAll();
        _view.Services.Clear();
        foreach (var service in services)
        {
            _view.Services.Add(new ServiceViewModel(service.Key, service.Value));
        }
    }
}
