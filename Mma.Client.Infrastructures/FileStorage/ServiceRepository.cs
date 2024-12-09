using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Infrastructures.FileStorage;

/// <summary>
/// This class is used to read the services from a file.
/// </summary>
public class ServiceRepository : IServiceAdo
{
    private readonly string _filePath;

    /// <summary>
    /// Initializes a new instance of the <see cref="ServiceRepository"/> class.
    /// </summary>
    /// Constructor
    /// <param name="filePath">The services csv file path.</param>
    public ServiceRepository(string filePath)
    {
        _filePath = filePath;
    }

    public IDictionary<int, string> GetAll()
    {
        IDictionary<int, string> services = new Dictionary<int, string>();
        using (var reader = new StreamReader(_filePath))
        {
            reader.ReadLine();
            string? line = reader.ReadLine();
            while (line != null)
            {
                var service = ParseLine(line);
                services.Add(service.IdService, service.Description);
                line = reader.ReadLine();
            }
        }

        return services;
    }

    private Service ParseLine(string line)
    {
        string[] values = line.Split(',');
        if (values.Length != 2)
        {
            throw new IndexOutOfRangeException("Le nombre de colonne n'est pas correct");
        }

        var service = new Service(int.Parse(values[0]), values[1]);
        return service;
    }
}
