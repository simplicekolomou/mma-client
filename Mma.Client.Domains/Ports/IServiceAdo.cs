using Mma.Client.Domains.Entities;

namespace Mma.Client.Domains.Ports;

public interface IServiceAdo
{
    IDictionary<int, string> GetAll();

    Service? GetById(int id);
}
