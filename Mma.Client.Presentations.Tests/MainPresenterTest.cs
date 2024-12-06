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
    private IMyCalendar _myCalendar;
    private IUserAndRoomAdo<Room> _rooms;
    private IReservationRequest _reservationRequest;
    private MainPresenter _presenter;
    private MainPresenterServices _services;
    private TimeSlotManager _timeSlotManager;
    private IMainView _view;
    private ReservationManager _reservationManager;
    private IServiceAdo _serviceAdo;

    [SetUp]
    public void SetUp()
    {
        _serviceAdo = Substitute.For<IServiceAdo>();
        _view = Substitute.For<IMainView>();
        _myCalendar = Substitute.For<IMyCalendar>();
        _rooms = Substitute.For<IUserAndRoomAdo<Room>>();
        _reservationRequest = Substitute.For<IReservationRequest>();
        _reservationManager = Substitute.For<ReservationManager>(_reservationRequest, _view, "R001");
        _services = Substitute.For<MainPresenterServices>(_view, _rooms, "R001", _reservationManager);
        _presenter = new MainPresenter(_myCalendar, _services, _serviceAdo);
        _timeSlotManager = Substitute.For<TimeSlotManager>(_myCalendar, _view, "R001");
    }

    [Test]
    public void Should_throw_exception_when_room_not_found()
    {
        _rooms.GetById("R001").Returns((Room)null);
        Assert.Throws<RoomNotFoundException>(() => _presenter.InitializeRoomViewModel());
    }

    [Test]
    public void Should_setRoomViewModel_when_room_found()
    {
        var room = new Room("R001", "Room 1", 10);
        _rooms.GetById("R001").Returns(room);
        _presenter.InitializeRoomViewModel();
        _services.View.Received().RoomViewModel = Is<RoomViewModel>(r => r.IdRoom == "R001" && r.NameRoom == "Room 1");
    }

    [Test]
    public void Should_setError_when_weekend()
    {
        _services.View.Date.Returns(new DateOnly(2023, 10, 7)); // Saturday
        _timeSlotManager.LoadTimeSlotViewModelsForDate(new DateOnly(2023, 10, 7));;
        Assert.That("Impossible de réserver un week-end" == _services.View.MyError);
    }

    [Test]
    public void Should_add_timeSlotViewModels_when_not_weekend()
    {
        _services.View.Date.Returns(new DateOnly(2023, 10, 6)); // Friday
        var slots = new Dictionary<Slot, Availability>
        {
            { new Slot(new TimeOnly(9, 0), new TimeOnly(9, 30)), Availability.Available },
            { new Slot(new TimeOnly(9, 30), new TimeOnly(10, 0)), Availability.Occupied }
        };
        _myCalendar.BuildCalendar("R001", _services.View.Date).Returns(slots);
        _timeSlotManager.LoadTimeSlotViewModelsForDate(new DateOnly(2023, 10, 6));
        Assert.That(_services.View.TimeSlotViewModels.Count, Is.EqualTo(2));
        Assert.That(Availability.Available == _services.View.TimeSlotViewModels[0].Availability);
        Assert.That(Availability.Occupied == _services.View.TimeSlotViewModels[1].Availability);
    }

    [Test]
    public void Should_setError_when_the_day_is_weekend()
    {
        _services.View.ReservationDate.Returns(new DateOnly(2023, 10, 7)); // Saturday
        _presenter.OnAddEvent();
        Assert.That("Impossible de réserver un week-end" == _services.View.MyError);
    }

    [Test]
    public void Should_processReservation_when_not_weekend()
    {
        _services.View.ReservationDate.Returns(new DateOnly(2023, 10, 6)); // Friday
        _services.View.Matricule.Returns("12345");
        _services.View.Slot.Returns(new Slot(new TimeOnly(9, 0), new TimeOnly(9, 30)));
        _services.View.Description.Returns("Meeting");
        _services.View.NbPerson.Returns(5);
        _reservationRequest.IsValidReservation(Any<Reservation>()).Returns(true);
        _presenter.OnAddEvent();
        _services.ReservationManager.Received().ProcessReservation();
    }

    [Test]
    public void Should_setErrorMessage_when_weekend()
    {
        _timeSlotManager.LoadTimeSlotViewModelsForDate(new DateOnly(2023, 10, 7)); // Saturday
        Assert.That("Impossible de réserver un week-end" == _services.View.MyError);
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
        _timeSlotManager.LoadTimeSlotViewModelsForDate(date);
        Assert.That(_services.View.TimeSlotViewModels.Count, Is.EqualTo(2));
        Assert.That(Availability.Available == _services.View.TimeSlotViewModels[0].Availability);
        Assert.That(Availability.Occupied == _services.View.TimeSlotViewModels[1].Availability);
    }

    [Test]
    public void Should_set_errorMessage_when_isWeekend()
    {
        // Arrange
        _services.View.ReservationDate = new DateOnly(2024, 11, 10); // Assuming this is a weekend date

        // Act
        _presenter.OnAddEvent();

        // Assert
        Assert.That(_services.View.MyError.Equals("Impossible de réserver un week-end"));
        _reservationRequest.DidNotReceive().AddReservation(Arg.Any<Reservation>(), new HashSet<int>());
    }

    /*[Test]
    public void Should_calls_AddReservation_when_validReservation()
    {
        // Arrange
        _services.View.ReservationDate = DateOnly.FromDateTime(DateTime.Now);
        _services.View.Matricule = "A123456";
        _services.View.Description = "Meeting";
        _services.View.Slot = new Slot(TimeOnly.FromDateTime(DateTime.Now), TimeOnly.FromDateTime(DateTime.Now));
        _services.View.NbPerson = 5;
        Room room = new Room("R001", "Room 1", 6);
        _rooms.GetAll().Returns(new List<Room>());
        _rooms.GetById("R001").Returns(room);

        var reservation = new Reservation("R001", _services.View.Matricule, _services.View.ReservationDate, _services.View.Slot, _services.View.Description, _services.View.NbPerson);
        _reservationRequest.IsValidReservation(reservation).Returns(true);

        // Act
        _presenter.OnAddEvent();

        // Assert
        _reservationRequest.Received(1).AddReservation(Arg.Any<Reservation>(), new HashSet<int>());
    }*/

    [Test]
    public void Should_launch_initializesViewModels()
    {
        // Act
        _services.View.ReservationDate = DateOnly.FromDateTime(DateTime.Now);
        _services.View.Slot = new Slot(TimeOnly.FromDateTime(DateTime.Now), TimeOnly.FromDateTime(DateTime.Now));
        Slot slot = new Slot(TimeOnly.MinValue, TimeOnly.MinValue);
        Room room = new Room("R001", "Room 1", 6);
        _rooms.GetAll().Returns(new List<Room>());
        _rooms.GetById("R001").Returns(room);
        _myCalendar.NextOccupationSlot("R001", _services.View.ReservationDate, _services.View.Slot).Returns("");
        _myCalendar.VerifyAvailability("R001", _services.View.ReservationDate, _services.View.Slot).Returns((Reservation)null);

        _presenter.Launch();

        // Assert
        _services.View.Received(1).DateForTimeSlotViewModelsChanged += Arg.Any<EventHandler<EventArgs>>();
        _services.View.Received(1).AddReservation += Arg.Any<EventHandler<EventArgs>>();
        _services.View.Received(1).TimeSlotViewModels = Arg.Any<List<TimeSlotViewModel>>();
    }

    /*[Test]
    public void Should_show_errorMessage_when_invalid_reservation()
    {
        // Arrange
        var reservation = new Reservation("R001", "12345", DateOnly.FromDateTime(DateTime.Now), new Slot(TimeOnly.FromDateTime(DateTime.Now), TimeOnly.FromDateTime(DateTime.Now).AddMinutes(30)), "Meeting", 5);
        _reservationRequest.IsValidReservation(reservation).Returns(false);

        // Act
        _presenter.OnAddEvent();

        // Assert
        Assert.That(_services.View.MyError, Is.EqualTo(string.Empty));
        _reservationRequest.DidNotReceive().AddReservation(Arg.Any<Reservation>(), new HashSet<int>());
    }*/
}
