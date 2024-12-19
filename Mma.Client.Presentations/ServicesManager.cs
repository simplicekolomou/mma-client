using Mma.Client.Domains.Ports;

namespace Mma.Client.Presentations;

/// <summary>
/// This class is responsible for managing the services.
/// </summary>
public class ServicesManager
{
    private readonly IServiceAdo _serviceAdo;

    /// <summary>
    /// Initializes a new instance of the <see cref="ServicesManager"/> class.
    /// </summary>
    /// <param name="serviceAdo">The service's ado.</param>
    public ServicesManager(IServiceAdo serviceAdo)
    {
        _serviceAdo = serviceAdo;
    }

    /// <summary>
    /// This method loads the services.
    /// </summary>
    /// <returns>Returns a dictionnary that contains all the services.</returns>
    public IDictionary<int, string> LoadServices()
    {
        return _serviceAdo.GetAll();
    }
}
