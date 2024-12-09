using Mma.Client.Domains.Entities;

namespace Mma.Client.Domains.Ports;

/// <summary>
/// This interface is used to define the contract for the Service Ado.
/// </summary>
public interface IServiceAdo
{
    /// <summary>
    /// This method is used to get all the services.
    /// </summary>
    /// <returns>Returns a dictionary whose keys are service ids and values are descriptions.</returns>
    IDictionary<int, string> GetAll();
}
