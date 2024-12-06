using Mma.Client.Domains.Ports;
using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations;

public class ServicesManager
{
    private readonly IMainView _view;
    private readonly IServiceAdo _serviceAdo;

    public ServicesManager(IMainView view, IServiceAdo serviceAdo)
    {
        _view = view;
        _serviceAdo = serviceAdo;
    }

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
