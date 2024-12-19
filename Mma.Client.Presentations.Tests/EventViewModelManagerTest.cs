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
    private IMyCalendar _myCalendar;
    private MainPresenterServices _mainPresenterServices;
    private EventViewModelManager _eventViewModelManager;
    private IReservationManager _reservationManager;
    private IUserAndRoomAdo<Room> _roomAdo;
    private IMainView _view;

    [SetUp]
    public void SetUp()
    {
        _myCalendar = Substitute.For<IMyCalendar>();
        _roomAdo = Substitute.For<IUserAndRoomAdo<Room>>();
        _view = Substitute.For<IMainView>();
        _reservationManager = Substitute.For<IReservationManager>();
        _mainPresenterServices = new MainPresenterServices(_roomAdo, "R001", _reservationManager);
        _eventViewModelManager = new EventViewModelManager(_myCalendar, _mainPresenterServices, _view);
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
        var slot = new Slot(new TimeOnly(10, 0), new TimeOnly(10, 30));
        _reservationManager.IsWeekend(date).Returns(false);
        _reservationManager.IsWorkingSlot(slot).Returns(false);

        // Act
        _eventViewModelManager.InitializeEventViewModel();

        // Assert
        _view.Received().EventViewModel = Arg.Is<EventViewModel>(evm => evm.Description == "Fermé");
    }
}
