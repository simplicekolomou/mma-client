using Ical.Net;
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
        _calendarLoader.Load(path);

        // Assert
        Assert.That(_calendarLoader, Is.Not.Null);
        Assert.That(_calendarLoader.Load(_path).Calendar, Is.Not.Null);
        Assert.That(_calendarLoader.Load(_path).Calendar.Events, Is.Not.Null);
        Assert.That(_calendarLoader.Load(_path).Calendar.Events.Count, Is.EqualTo(0));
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
