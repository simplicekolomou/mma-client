using Mma.Client.Domains;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;
using Mma.Client.Infrastructures.exceptions;
using Mma.Client.Infrastructures.FileStorage;
using NSubstitute;

namespace Mma.Client.Infrastructures.Tests.FileStorage;

public class CalendarRepositoryTest
{
    private readonly string _path = Path.Combine("Resources", "calendar.ics");
    private readonly string _temporalPath = Path.Combine("Resources", "temporalCalendar.ics");
    private ICalendarRepository _calendarRepository;
    private IUserAndRoomAdo<User> _users;
    private DateOnly _date;

    [SetUp]
    public void Setup()
    {
        _date = DateOnly.FromDateTime(DateTime.Now);
        _users = Substitute.For<IUserAndRoomAdo<User>>();
        _calendarRepository = new CalendarRepository(_temporalPath, _users);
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
    public void Should_throw_invalidFileException_when_file_path_is_null(){
        Assert.Throws<InvalidFilePathException>(() => {
            new CalendarRepository(null, _users);
        }, "chemin inexistant");
    }

    [Test]
    public void Should_throw_invalidFileException_when_file_path_is_empty(){
        Assert.Throws<InvalidFilePathException>(() =>
        {
            new CalendarRepository("", _users);
        }, "chemin inexistant");
    }

    [Test]
    public void Should_throw_invalidFileException_when_file_path_is_whitespace(){
        Assert.Throws<InvalidFilePathException>(() => {
            new CalendarRepository(" ", _users);
        }, "chemin inexistant");
    }

    [Test]
    public void Should_create_instance_of_CalendarRepository_when_path_is_correct(){
        Assert.That(!_calendarRepository.Equals(null));
    }

    [Test]
    public void Should_return_events_for_room()
    {
        var reservation = new Reservation("LC1", "AF0001", _date, new Slot(new TimeOnly(9, 00), new TimeOnly(10, 00)), "description", 8);
        _calendarRepository.AddReservationAndServices(reservation, new HashSet<int>());
        var reservations = _calendarRepository.LoadEventsForRoom("LC1", _date);
        Assert.That(reservations.Count() == 1);
        Assert.That(reservations.First().Slot == reservation.Slot);
    }

    [Test]
    public void Should_return_empty_list_when_no_events_for_room()
    {
        var events = _calendarRepository.LoadEventsForRoom("LC4", _date);
        Assert.That(events.Count() == 0);
    }

    [Test]
    public void Should_return_empty_list_when_room_not_found()
    {
        var events = _calendarRepository.LoadEventsForRoom("LC10", _date);
        Assert.That(events.Count() == 0);
    }

    [Test]
    public void Should_add_event_to_calendar()
    {
        var reservation = new Reservation("R001", "AF0001", DateOnly.FromDateTime(DateTime.Now), new Slot(new TimeOnly(10, 00), new TimeOnly(11, 00)), "description", 8);
        _calendarRepository.AddReservationAndServices(reservation, new HashSet<int>());
        var reservations = _calendarRepository.LoadEventsForRoom("R001", _date);
        Assert.That(reservations.Count() == 1);
        Assert.That(reservations.First().Slot == new Slot(new TimeOnly(10, 00), new TimeOnly(11, 00)));
    }

}
