using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Infrastructures.FileStorage;

public class ServiceRepository : IServiceAdo
{
    private readonly string _filePath;

    public ServiceRepository(string filePath)
    {
        _filePath = filePath;
    }
    public IDictionary<int, string> GetAll()
    {
        return new Dictionary<int, string>();
    }

    public Service? GetById(int id)
    {
        return null;
    }
}
