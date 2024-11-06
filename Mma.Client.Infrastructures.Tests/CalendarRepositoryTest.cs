using Mma.Client.Domains;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Services;
using Mma.Client.Infrastructures.exceptions;

namespace Mma.Client.Infrastructures.Tests;

public class CalendarRepositoryTest
{
    private readonly string _path = Path.Combine("../../../", "resources", "calendar.ics");
    private readonly string _temporalPath = Path.Combine("../../../", "resources", "temporalCalendar.ics");
    private ICalendarRepository _calendarRepository;
    private Event _myEvent;

    [SetUp]
    public void Setup()
    {
        _calendarRepository = new CalendarRepository(_temporalPath);
            _myEvent = new Event("LC3", new DateOnly(2024, 11, 05), new Slot(new TimeOnly(10, 00), new TimeOnly(11, 00)), "description", new User("AF0001", "name", "email"));
        // Copie du fichier source vers le fichier temporaire
        File.Copy(_path, _temporalPath, true);
    }

    [TearDown]
    public void Teardown()
    {
        // Suppression du fichier temporaire après chaque test
        if (File.Exists(_temporalPath))
        {
            File.Delete(_temporalPath);
        }
    }

    [Test]
    public void should_throw_InvalidFileException_when_file_path_is_null(){
        Assert.Throws<InvalidFilePathException>(() => {
            new CalendarRepository(null);
        }, "chemin inexistant");
    }

    [Test]
    public void should_throw_InvalidFileException_when_file_path_is_empty(){
        Assert.Throws<InvalidFilePathException>(() => {
            new CalendarRepository("");
        }, "chemin inexistant");
    }

    [Test]
    public void should_throw_InvalidFileException_when_file_path_is_whitespace(){
        Assert.Throws<InvalidFilePathException>(() => {
            new CalendarRepository(" ");
        }, "chemin inexistant");
    }

    [Test]
    public void should_create_instance_of_CalendarRepository_when_path_is_correct(){
        Assert.That(!_calendarRepository.Equals(null));
    }

    [Test]
    public void should_return_events_for_room()
    {
        var events = _calendarRepository.LoadEventsForRoom("LC1");
        Assert.That(events.Count() == 2);
        Assert.That(events.First().Slot == new Slot(new TimeOnly(9, 00), new TimeOnly(10, 00)));
    }

    [Test]
    public void should_return_empty_list_when_no_events_for_room()
    {
        var events = _calendarRepository.LoadEventsForRoom("LC4");
        Assert.That(events.Count() == 0);
    }

    [Test]
    public void should_return_empty_list_when_room_not_found()
    {
        var events = _calendarRepository.LoadEventsForRoom("LC10");
        Assert.That(events.Count() == 0);
    }

    [Test]
    public void should_add_event_to_calendar()
    {
        var newEvent = new Event("R001", new DateOnly(2024, 11, 05), new Slot(new TimeOnly(10, 00), new TimeOnly(11, 00)), "description", new User("AF0001", "name", "email"));
        _calendarRepository.AddEvent(newEvent);
        var events = _calendarRepository.LoadEventsForRoom("R001");
        Assert.That(events.Count() == 1);
        Assert.That(events.First().Slot == new Slot(new TimeOnly(10, 00), new TimeOnly(11, 00)));
    }

}
