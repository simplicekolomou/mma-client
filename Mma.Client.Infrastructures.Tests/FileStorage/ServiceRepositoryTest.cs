using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;
using Mma.Client.Infrastructures.FileStorage;

namespace Mma.Client.Infrastructures.Tests.FileStorage;

[TestFixture]
[TestOf(typeof(ServiceRepository))]
public class ServiceRepositoryTest
{
    private readonly string _path = Path.Combine("Resources", "services.csv");
    private readonly string _temporalPath = Path.Combine("Resources", "temporalServices.csv");
    private IServiceAdo _serviceRepository;

    [SetUp]
    public void Setup()
    {
        _serviceRepository = new ServiceRepository(_path);
        // Copy the source file to the temporary file
        File.Copy(_path, _temporalPath, true);
    }

    [TearDown]
    public void Teardown()
    {
        // Delete the temporary file after each test
        if (File.Exists(_temporalPath))
        {
            File.Delete(_temporalPath);
        }
    }

    [Test]
    public void should_load_all_services()
    {
        // Arrange

        // Act
        IDictionary<int, string> services = _serviceRepository.GetAll();

        // Assert
        Assert.That(services.Count, Is.EqualTo(4));
        Assert.That(services, Does.Contain(new KeyValuePair<int, string>(1, "Cafe et boissons")));
    }

    [Test]
    public void should_throw_IndexOutOfRangeException_when_line_is_invalid()
    {
        // Arrange
        string invalidLine = "1,projecteur,20";
        var serviceRepository = new ServiceRepository(_path);

        // Act & Assert
        Assert.Throws<IndexOutOfRangeException>(() => serviceRepository.ParseLine(invalidLine));
    }
    [Test]
    public void should_parse_line_to_service()
    {
        // Arrange
        string line = "1,projecteur";
        Service expectedService = new Service(1, "projecteur");
        var serviceRepository = new ServiceRepository(_path);

        // Act
        Service service = serviceRepository.ParseLine(line);

        // Assert
        Assert.That(service, Is.EqualTo(expectedService));
    }
}
