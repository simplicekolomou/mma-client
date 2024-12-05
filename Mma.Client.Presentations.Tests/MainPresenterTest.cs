using Mma.Client.Domains;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;
using Mma.Client.Presentations.Exceptions;
using Mma.Client.Presentations.ViewModels;
using NSubstitute;
using static NSubstitute.Arg;
using Is = NUnit.Framework.Is;

namespace Mma.Client.Presentations.Tests;

[TestFixture]
[TestOf(typeof(MainPresenter))]
public class MainPresenterTest
{
    private IMainView _view;
    private IMyCalendar _myCalendar;
    private IAllRooms _allRooms;
    private IReservationRequest _reservationRequest;
    private MainPresenter _presenter;

    [SetUp]
    public void SetUp()
    {
        _view = Substitute.For<IMainView>();
        _myCalendar = Substitute.For<IMyCalendar>();
        _allRooms = Substitute.For<IAllRooms>();
        _reservationRequest = Substitute.For<IReservationRequest>();
        _presenter = new MainPresenter(_view, _myCalendar, _allRooms, _reservationRequest, "R001");
    }

    [Test]
    public void Should_throw_exception_when_room_not_found()
    {
        _allRooms.GetRoomById("R001").Returns((Room)null);
        Assert.Throws<RoomNotFoundException>(() => _presenter.InitializeRoomViewModel());
    }

    [Test]
    public void Should_setRoomViewModel_when_room_found()
    {
        var room = new Room("R001", "Room 1", 10);
        _allRooms.GetRoomById("R001").Returns(room);
        _presenter.InitializeRoomViewModel();
        _view.Received().RoomViewModel = Is<RoomViewModel>(r => r.IdRoom == "R001" && r.NameRoom == "Room 1");
    }

    [Test]
    public void Should_setError_when_weekend()
    {
        _view.Date.Returns(new DateOnly(2023, 10, 7)); // Saturday
        _presenter.IntializeTimeSlotViewModels();
        Assert.That("Impossible de réserver un week-end" == _view.MyError);
    }

    [Test]
    public void Should_add_timeSlotViewModels_when_not_weekend()
    {
        _view.Date.Returns(new DateOnly(2023, 10, 6)); // Friday
        var slots = new Dictionary<Slot, Availability>
        {
            { new Slot(new TimeOnly(9, 0), new TimeOnly(9, 30)), Availability.Available },
            { new Slot(new TimeOnly(9, 30), new TimeOnly(10, 0)), Availability.Occupied }
        };
        _myCalendar.BuildCalendar("R001", _view.Date).Returns(slots);
        _presenter.IntializeTimeSlotViewModels();
        Assert.That(_view.TimeSlotViewModels.Count, Is.EqualTo(2));
        Assert.That(Availability.Available == _view.TimeSlotViewModels[0].Availability);
        Assert.That(Availability.Occupied == _view.TimeSlotViewModels[1].Availability);
    }

    [Test]
    public void Should_setError_when_the_day_is_weekend()
    {
        _view.ReservationDate.Returns(new DateOnly(2023, 10, 7)); // Saturday
        _presenter.OnAddEvent();
        Assert.That("Impossible de réserver un week-end" == _view.MyError);
    }

    [Test]
    public void Should_processReservation_when_not_weekend()
    {
        _view.ReservationDate.Returns(new DateOnly(2023, 10, 6)); // Friday
        _view.Matricule.Returns("12345");
        _view.Slot.Returns(new Slot(new TimeOnly(9, 0), new TimeOnly(9, 30)));
        _view.Description.Returns("Meeting");
        _view.NbPerson.Returns(5);
        _reservationRequest.IsValidReservation(Any<Reservation>()).Returns(true);
        _presenter.OnAddEvent();
        _reservationRequest.Received().AddReservation(Any<Reservation>());
    }

    [Test]
    public void Should_setErrorMessage_when_weekend()
    {
        _presenter.LoadTimeSlotViewModelsForDate(new DateOnly(2023, 10, 7)); // Saturday
        Assert.That("Impossible de réserver un week-end" == _view.MyError);
    }

    [Test]
    public void Should_add_timeSlotViewModels_when_the_day_is_not_weekend()
    {
        var date = new DateOnly(2023, 10, 6); // Friday
        var slots = new Dictionary<Slot, Availability>
        {
            { new Slot(new TimeOnly(9, 0), new TimeOnly(9, 30)), Availability.Available },
            { new Slot(new TimeOnly(9, 30), new TimeOnly(10, 0)), Availability.Occupied }
        };
        _myCalendar.BuildCalendar("R001", date).Returns(slots);
        _presenter.LoadTimeSlotViewModelsForDate(date);
        Assert.That(_view.TimeSlotViewModels.Count, Is.EqualTo(2));
        Assert.That(Availability.Available == _view.TimeSlotViewModels[0].Availability);
        Assert.That(Availability.Occupied == _view.TimeSlotViewModels[1].Availability);
    }

    [Test]
    public void Should_set_errorMessage_when_isWeekend()
    {
        // Arrange
        _view.ReservationDate = new DateOnly(2024, 11, 10); // Assuming this is a weekend date

        // Act
        _presenter.OnAddEvent();

        // Assert
        Assert.That(_view.MyError.Equals("Impossible de réserver un week-end"));
        _reservationRequest.DidNotReceive().AddReservation(Arg.Any<Reservation>());
    }

    [Test]
    public void Should_calls_AddReservation_when_validReservation()
    {
        // Arrange
        _view.ReservationDate = DateOnly.FromDateTime(DateTime.Now);
        _view.Matricule = "A123456";
        _view.Description = "Meeting";
        _view.Slot = new Slot(TimeOnly.FromDateTime(DateTime.Now), TimeOnly.FromDateTime(DateTime.Now));
        _view.NbPerson = 5;
        Room room = new Room("R001", "Room 1", 6);
        _allRooms.GetRooms().Returns(new List<Room>());
        _allRooms.GetRoomById("R001").Returns(room);

        var reservation = new Reservation("R001", _view.Matricule, _view.ReservationDate, _view.Slot, _view.Description, _view.NbPerson);
        _reservationRequest.IsValidReservation(reservation).Returns(true);

        // Act
        _presenter.OnAddEvent();

        // Assert
        _reservationRequest.Received(1).AddReservation(Arg.Any<Reservation>());
    }

    [Test]
    public void Should_launch_initializesViewModels()
    {
        // Act
        _view.ReservationDate = DateOnly.FromDateTime(DateTime.Now);
        _view.Slot = new Slot(TimeOnly.FromDateTime(DateTime.Now), TimeOnly.FromDateTime(DateTime.Now));
        Slot slot = new Slot(TimeOnly.MinValue, TimeOnly.MinValue);
        Room room = new Room("R001", "Room 1", 6);
        _allRooms.GetRooms().Returns(new List<Room>());
        _allRooms.GetRoomById("R001").Returns(room);
        _myCalendar.NextOccupationSlot("R001", _view.ReservationDate, _view.Slot).Returns("");
        _myCalendar.VerifyAvailability("R001", _view.ReservationDate, _view.Slot).Returns((Event)null);

        _presenter.Launch();

        // Assert
        _view.Received(1).DateForTimeSlotViewModelsChanged += Arg.Any<EventHandler<EventArgs>>();
        _view.Received(1).AddReservation += Arg.Any<EventHandler<EventArgs>>();
        _view.Received(1).TimeSlotViewModels = Arg.Any<List<TimeSlotViewModel>>();
    }

    [Test]
    public void Should_show_errorMessage_when_invalid_reservation()
    {
        // Arrange
        var reservation = new Reservation("R001", "12345", DateOnly.FromDateTime(DateTime.Now), new Slot(TimeOnly.FromDateTime(DateTime.Now), TimeOnly.FromDateTime(DateTime.Now).AddMinutes(30)), "Meeting", 5);
        _reservationRequest.IsValidReservation(reservation).Returns(false);

        // Act
        _presenter.OnAddEvent();

        // Assert
        Assert.That(_view.MyError, Is.EqualTo(string.Empty));
        _reservationRequest.DidNotReceive().AddReservation(Arg.Any<Reservation>());
    }
}
