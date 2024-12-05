using Mma.Client.Domains;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;
using Mma.Client.Infrastructures.exceptions;
using Mma.Client.Infrastructures.FileStorage;

namespace Mma.Client.Infrastructures.Tests;

public class CalendarRepositoryTest
{
    private readonly string _path = Path.Combine("Resources", "calendar.ics");
    private readonly string _temporalPath = Path.Combine("Resources", "temporalCalendar.ics");
    private ICalendarRepository _calendarRepository;
    private DateOnly _date;

    [SetUp]
    public void Setup()
    {
        _date = DateOnly.FromDateTime(DateTime.Now);
        _calendarRepository = new CalendarRepository(_temporalPath);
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
        Assert.Throws<InvalidFilePathException>(() =>
        {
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
        var myEvent = new Event("LC1", _date, new Slot(new TimeOnly(9, 00), new TimeOnly(10, 00)), "description", new User("AF0001", "name", "email"));
        _calendarRepository.AddReservationAndServices(myEvent);
        var events = _calendarRepository.LoadEventsForRoom("LC1", _date);
        Assert.That(events.Count() == 1);
        Assert.That(events.First().Slot == myEvent.Slot);
    }

    [Test]
    public void should_return_empty_list_when_no_events_for_room()
    {
        var events = _calendarRepository.LoadEventsForRoom("LC4", _date);
        Assert.That(events.Count() == 0);
    }

    [Test]
    public void should_return_empty_list_when_room_not_found()
    {
        var events = _calendarRepository.LoadEventsForRoom("LC10", _date);
        Assert.That(events.Count() == 0);
    }

    [Test]
    public void should_add_event_to_calendar()
    {
        var newEvent = new Event("R001", DateOnly.FromDateTime(DateTime.Now), new Slot(new TimeOnly(10, 00), new TimeOnly(11, 00)), "description", new User("AF0001", "name", "email"));
        _calendarRepository.AddReservationAndServices(newEvent);
        var events = _calendarRepository.LoadEventsForRoom("R001", _date);
        Assert.That(events.Count() == 1);
        Assert.That(events.First().Slot == new Slot(new TimeOnly(10, 00), new TimeOnly(11, 00)));
    }

}
