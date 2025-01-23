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
    private IMainView _view;
    private ReservationManager _reservationManager;
    private MainPresenterServices _mainPresenterService;
    private IServiceAdo _serviceAdo;
    private EventViewModelManager _eventViewModelManager;

    [SetUp]
    public void SetUp()
    {
        _view = Substitute.For<IMainView>();
        _myCalendar = Substitute.For<IMyCalendar>();
        _rooms = Substitute.For<IUserAndRoomAdo<Room>>();
        _serviceAdo = Substitute.For<IServiceAdo>();
        _reservationRequest = Substitute.For<IReservationRequest>();
        _reservationManager = Substitute.For<ReservationManager>(_reservationRequest, _view, "R01");
        _eventViewModelManager = Substitute.For<EventViewModelManager>(_myCalendar, _reservationManager, _view, "R01");
        _mainPresenterService = Substitute.For<MainPresenterServices>(_rooms, _reservationManager, _eventViewModelManager, _serviceAdo);
        _presenter = new MainPresenter(_myCalendar, _mainPresenterService, _view, "R01");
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
        var room = new Room("R01", "Room 1", 10);
        _rooms.GetById("R01").Returns(room);
        _presenter.InitializeRoomViewModel();
        _view.Received().RoomViewModel = Is<RoomViewModel>(r => r.IdRoom == "R01" && r.NameRoom == "Room 1");
    }

    [Test]
    public void Should_add_timeSlotViewModels_when_not_weekend()
    {
        _view.Date.Returns(new DateOnly(2024, 12, 20)); // Friday
        var slots = new Dictionary<Slot, Availability>
        {
            { new Slot(new TimeOnly(9, 0), new TimeOnly(9, 30)), Availability.Available },
            { new Slot(new TimeOnly(9, 30), new TimeOnly(10, 0)), Availability.Occupied }
        };
        _myCalendar.BuildCalendar("R01", _view.Date).Returns(slots);
        _presenter.LoadTimeSlotViewModelsForDate(new DateOnly(2024, 12, 20));
        Assert.That(_view.TimeSlotViewModels.Count, Is.EqualTo(2));
        Assert.That(Availability.Available == _view.TimeSlotViewModels[0].Availability);
        Assert.That(Availability.Occupied == _view.TimeSlotViewModels[1].Availability);
    }

    [Test]
    public void Should_setError_when_the_day_is_weekend()
    {
        _view.ReservationDate.Returns(new DateOnly(2024, 12, 14)); // Saturday
        _presenter.OnAddEvent();
        Assert.That("Impossible de réserver un week-end" == _view.MyError);
    }

    [Test]
    public void Should_processReservation_when_not_weekend()
    {
        _view.ReservationDate.Returns(new DateOnly(2024, 12, 20)); // Friday
        _view.Matricule.Returns("A123456");
        _view.Slot.Returns(new SlotViewModel(new TimeOnly(9, 0), new TimeOnly(9, 30)));
        _view.Description.Returns("Meeting");
        _view.NbPerson.Returns(5);
        _reservationRequest.IsValidReservation(Any<Reservation>()).Returns(true);
        _presenter.OnAddEvent();
        _mainPresenterService.Received().ProcessReservation();
    }

    [Test]
    public void Should_add_timeSlotViewModels_when_the_day_is_not_weekend()
    {
        var date = new DateOnly(2024, 12, 20); // Friday
        var slots = new Dictionary<Slot, Availability>
        {
            { new Slot(new TimeOnly(9, 0), new TimeOnly(9, 30)), Availability.Available },
            { new Slot(new TimeOnly(9, 30), new TimeOnly(10, 0)), Availability.Occupied }
        };
        _myCalendar.BuildCalendar("R01", date).Returns(slots);
        _presenter.LoadTimeSlotViewModelsForDate(date);
        Assert.That(_view.TimeSlotViewModels.Count, Is.EqualTo(2));
        Assert.That(Availability.Available == _view.TimeSlotViewModels[0].Availability);
        Assert.That(Availability.Occupied == _view.TimeSlotViewModels[1].Availability);
    }

    [Test]
    public void Should_set_errorMessage_when_isWeekend()
    {
        // Arrange
        _view.ReservationDate = new DateOnly(2024, 12, 14);

        // Act
        _presenter.OnAddEvent();

        // Assert
        Assert.That(_view.MyError.Equals("Impossible de réserver un week-end"));
        _reservationRequest.DidNotReceive().AddReservation(Arg.Any<Reservation>(), new HashSet<int>());
    }

    [Test]
    public void Should_launch_initializesViewModels()
    {
        // Act
        _view.ReservationDate = DateOnly.FromDateTime(DateTime.Now);
        _view.Slot = new SlotViewModel(TimeOnly.FromDateTime(DateTime.Now), TimeOnly.FromDateTime(DateTime.Now));
        Slot slot = new Slot(TimeOnly.MinValue, TimeOnly.MinValue);
        Room room = new Room("R01", "Room 1", 6);
        _rooms.GetAll().Returns(new List<Room>());
        _rooms.GetById("R01").Returns(room);
        _myCalendar.NextOccupationSlot("R01", _view.ReservationDate, new Slot(_view.Slot.Start, _view.Slot.End)).Returns("");
        _myCalendar.VerifyAvailability("R01", _view.ReservationDate, new Slot(_view.Slot.Start, _view.Slot.End)).Returns((Reservation)null);

        _presenter.Launch();

        // Assert
        _view.Received(1).DateForTimeSlotViewModelsChanged += Arg.Any<EventHandler<EventArgs>>();
        _view.Received(1).AddReservation += Arg.Any<EventHandler<EventArgs>>();
        _view.Received(1).TimeSlotViewModels = Arg.Any<List<TimeSlotViewModel>>();
    }
}
