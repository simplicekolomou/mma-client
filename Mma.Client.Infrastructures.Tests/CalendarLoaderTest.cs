using Ical.Net;
using Mma.Client.Infrastructures.exceptions;
using Serilog;

namespace Mma.Client.Infrastructures.Tests;
[TestFixture]
[TestOf(typeof(CalendarLoader))]
public class CalendarLoaderTest
{

    private ICalendarLoader _calendarLoader;
    private readonly string _path = Path.Combine("Resources", "calendar.ics");
    private readonly string _pathTemp = Path.Combine("Resources", "test.ics");
    private ILogger _mockLogger = NSubstitute.Substitute.For<ILogger>();

    [SetUp]
    public void Setup()
    {
        _calendarLoader = new CalendarLoader(_mockLogger);
    }

    [Test]
    public void Should_return_null_when_file_isEmpty()
    {
        string path = Path.Combine("Resources", "empty.ics");
        // Arrange
        var calendarContent = "";
        File.WriteAllText(_path, calendarContent);

        // Act
        var result = _calendarLoader.Load(path);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public void Should_throw_invalidFilePathException_when_file_does_not_exist()
    {
        // Arrange
        var filePath = "nonexistent.ics";

        // Act & Assert
        Assert.Throws<InvalidFilePathException>(() =>
            _calendarLoader.Load(filePath
            ), "Erreur de chargement du calendrier");
    }

    [Test]
    public void Should_write_calendar_to_file()
    {
        // Arrange
        var calendar = new Calendar();

        // Act
        _calendarLoader.Save(_path, calendar);

        // Assert
        var content = File.ReadAllText(_path);
        Assert.That(!string.IsNullOrWhiteSpace(content));
    }
}
