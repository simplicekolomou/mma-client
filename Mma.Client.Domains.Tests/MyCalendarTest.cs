using Mma.Client.Domains.entities;
using Mma.Client.Domains.Services;
using NSubstitute;

namespace Mma.Client.Domains.Tests;

public class MyCalendarTest
{
    private IMyCalendar _myCalendar;
    private ICalendarRepository _calendarRepository;
    private IWorkingDaySlot _workingDaySlot;
    private Event _myEvent;
    private Slot _slot;
    [SetUp]
    public void SetUp()
    {
        _calendarRepository = Substitute.For<ICalendarRepository>();
        _workingDaySlot = Substitute.For<IWorkingDaySlot>();
        _myCalendar = new MyCalendar(_calendarRepository, _workingDaySlot);
        _myEvent = new Event("R001", new DateOnly(2024, 11, 06), new Slot(new TimeOnly(10, 0), new TimeOnly(11, 0)), "description", new User("A00001", "John Doe", "example@gmail.com"));
        _slot = new Slot(new TimeOnly(10, 0), new TimeOnly(11, 00));
    }

    [Test]
    public void should_build_calendar_and_return_availabilityMap()
    {
        var date = DateOnly.FromDateTime(DateTime.Now);
        _calendarRepository.LoadEventsForRoom("R001", date).Returns(new List<Event> { _myEvent });
        _workingDaySlot.GenerateSlots().Returns(new List<Slot> { _slot });

        var calendar = _myCalendar.BuildCalendar("R001", date);

        Assert.That(calendar.Count == 1);
        Assert.That(calendar[_slot] == Availability.Occupied);
        Assert.That(calendar.ContainsKey(_slot));
    }

    [Test]
    public void should_return_true_when_no_events_overlaps()
    {
        var date = DateOnly.FromDateTime(DateTime.Now);
        _calendarRepository.LoadEventsForRoom("R001", date).Returns(new List<Event>());

        var isAvailable = _myCalendar.IsRoomAvailable("R001", _slot, date);

        Assert.That(isAvailable);
    }

    [Test]
    public void should_return_false_when_events_overlaps()
    {
        var date = DateOnly.FromDateTime(DateTime.Now);
        _calendarRepository.LoadEventsForRoom("R001", date).Returns(new List<Event> { _myEvent });

        var isAvailable = _myCalendar.IsRoomAvailable("R001", _slot, date);

        Assert.That(!isAvailable);
    }

    [Test]
    public void should_return_reservationInfos_and_nextOccupation()
    {
        var date = DateOnly.FromDateTime(DateTime.Now);
        var newEvent1 = new Event("R002", DateOnly.FromDateTime(DateTime.Now), new Slot(new TimeOnly(8, 0), new TimeOnly(10, 30)), "description", new User("A00001", "John Doe", "example@gmail.com"));
        var newEvent2 = new Event("R002", DateOnly.FromDateTime(DateTime.Now), new Slot(new TimeOnly(15, 0), new TimeOnly(16, 0)), "description", new User("A00001", "John Doe", "example@gmail.com"));
        _calendarRepository.LoadEventsForRoom("R002", date).Returns(new List<Event> { newEvent1, newEvent2 });

        var reservationInfos = _myCalendar.VerifyAvailability("R002", date, newEvent1.Slot);

        Assert.That(reservationInfos, Is.Not.Null);
        Assert.That(reservationInfos?.IdRoom == "R002");
        Assert.That(reservationInfos?.User.Name == "John Doe");
        Assert.That(reservationInfos?.Slot.Start == new TimeOnly(8, 0));
    }

    [Test]
    public void should_return_reservationInfos_and_nextOccupation_when_no_nextOccupation()
    {
        var date = DateOnly.FromDateTime(DateTime.Now);
        var newEvent1 = new Event("R002", DateOnly.FromDateTime(DateTime.Now), new Slot(new TimeOnly(8, 0), new TimeOnly(10, 30)), "description", new User("A00001", "John Doe", ""));
        var expectedEvent = new Event("R002", DateOnly.FromDateTime(DateTime.Now), new Slot(new TimeOnly(12, 0), new TimeOnly(14, 30)), "description", new User("A00001", "John Doe", ""));

        _calendarRepository.LoadEventsForRoom("R002", date).Returns(new List<Event> { newEvent1, expectedEvent });
        var nextEvent = _myCalendar.NextOccupationSlot("R002", date, newEvent1.Slot);

        Assert.That(nextEvent, Is.Not.Null);
        Assert.That(nextEvent == new Slot(new TimeOnly(12, 0), new TimeOnly(14, 30)).ToString());
    }
}
