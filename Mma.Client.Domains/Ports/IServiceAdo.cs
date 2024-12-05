using Mma.Client.Domains.Entities;

namespace Mma.Client.Domains.Ports;

public interface IServiceAdo
{
    IEnumerable<Service> GetAll();

    Service? GetById(int id);
}
