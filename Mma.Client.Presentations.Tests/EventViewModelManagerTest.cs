using Mma.Client.Domains;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;
using Mma.Client.Presentations.ViewModels;
using NSubstitute;

namespace Mma.Client.Presentations.Tests;


[TestFixture]
[TestOf(typeof(EventViewModelManager))]
public class EventViewModelManagerTest
{
    private IUserAndRoomAdo<Room> _rooms;
    private IReservationManager _reservationManager;
    private EventViewModelManager _eventViewModelManager;
    private IServiceAdo _serviceAdo;
    private MainPresenterServices _mainPresenterServices;
    private IMyCalendar _myCalendar;
    private IMainView _view;

    [SetUp]
    public void SetUp()
    {
        _myCalendar = Substitute.For<IMyCalendar>();
        _view = Substitute.For<IMainView>();
        _rooms = Substitute.For<IUserAndRoomAdo<Room>>();
        _reservationManager = Substitute.For<IReservationManager>();
        _eventViewModelManager = Substitute.For<EventViewModelManager>(_myCalendar, _reservationManager, _view, "R01");
        _serviceAdo = Substitute.For<IServiceAdo>();
        _mainPresenterServices = new MainPresenterServices(_rooms, _reservationManager, _eventViewModelManager, _serviceAdo);
    }

    [Test]
    public void Should_call_processReservation_on_reservationManager()
    {
        // Act
        _mainPresenterServices.ProcessReservation();

        // Assert
        _reservationManager.Received(1).ProcessReservation();
    }

    [Test]
    public void Should_get_room_by_id_when_room_exists()
    {
        // Arrange
        var room = new Room ("R01", "Room1", 10);
        _rooms.GetById("R01").Returns(room);

        // Act
        var result = _mainPresenterServices.GetRoomById("R01");

        // Assert
        Assert.That(room.Equals(result));
    }

    [Test]
    public void Should_return_null_when_room_not_exists()
    {
        // Arrange
        _rooms.GetById("R001").Returns((Room)null);

        // Act
        var result = _mainPresenterServices.GetRoomById("R01");

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public void Should_call_initializeEventViewModel_on_eventViewModelManager()
    {
        // Act
        _mainPresenterServices.InitializeEventViewModel();

        // Assert
        _eventViewModelManager.Received(1).InitializeEventViewModel();
    }

    [Test]
    public void Should_return_list_of_services()
    {
        // Arrange
        var services = new Dictionary<int, string> { { 1, "Service1" }, { 2, "Service2" } };
        _serviceAdo.GetAll().Returns(services);

        // Act
        var result = _mainPresenterServices.LoadServices();

        // Assert
        //Assert.AreEqual(services, result);
    }

    [Test]
    public void Should_initialize_EventViewModel_for_weekend()
    {
        // Arrange
        _reservationManager.IsWeekend(Arg.Any<DateOnly>()).Returns(true);

        // Act
        _eventViewModelManager.InitializeEventViewModel();

        // Assert
        _view.Received().EventViewModel = Arg.Is<EventViewModel>(evm => evm.Description == "Fermé tous les week-end");
    }

    [Test]
    public void Should_initialize_EventViewModel_for_non_working_slot()
    {
        // Arrange
        var date = new DateOnly(2024, 12, 13); // Assume this is a weekday
        var slot = new SlotViewModel(new TimeOnly(10, 0), new TimeOnly(10, 30));
        _reservationManager.IsWeekend(date).Returns(false);
        _reservationManager.IsWorkingSlot(slot).Returns(false);

        // Act
        _eventViewModelManager.InitializeEventViewModel();

        // Assert
        _view.Received().EventViewModel = Arg.Is<EventViewModel>(evm => evm.Description == "Fermé");
    }
}
