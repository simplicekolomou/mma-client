using Mma.Client.Domains;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Services;
using Mma.Client.Presentations.ViewModels;
using NSubstitute;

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

    /*[Test]
    public void Launch_ShouldInitializeViewModels()
    {
        _presenter.Launch();
        _view.Received().RoomViewModel = Arg.Any<RoomViewModel>();
        _view.Received().EventViewModel = Arg.Any<EventViewModel>();
        _view.Received().TimeSlotViewModels = Arg.Any<List<TimeSlotViewModel>>();
    }*/

    [Test]
    public void InitializeRoomViewModel_ShouldThrowException_WhenRoomNotFound()
    {
        _allRooms.GetRoomById("R001").Returns((Room)null);
        Assert.Throws<RoomNotFoundException>(() => _presenter.InitializeRoomViewModel());
    }

    [Test]
    public void InitializeRoomViewModel_ShouldSetRoomViewModel_WhenRoomFound()
    {
        var room = new Room("R001", "Room 1", 10);
        _allRooms.GetRoomById("R001").Returns(room);
        _presenter.InitializeRoomViewModel();
        _view.Received().RoomViewModel = Arg.Is<RoomViewModel>(r => r.IdRoom == "R001" && r.NameRoom == "Room 1");
    }

    [Test]
    public void IntializeTimeSlotViewModels_ShouldSetError_WhenWeekend()
    {
        _view.Date.Returns(new DateOnly(2023, 10, 7)); // Saturday
        _presenter.IntializeTimeSlotViewModels();
        Assert.That("Impossible de réserver un week-end" == _view.MyError);
    }

    [Test]
    public void IntializeTimeSlotViewModels_ShouldAddTimeSlotViewModels_WhenNotWeekend()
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
    public void OnAddEvent_ShouldSetError_WhenWeekend()
    {
        _view.ReservationDate.Returns(new DateOnly(2023, 10, 7)); // Saturday
        _presenter.OnAddEvent();
        Assert.That("Impossible de réserver un week-end" == _view.MyError);
    }

    [Test]
    public void OnAddEvent_ShouldProcessReservation_WhenNotWeekend()
    {
        _view.ReservationDate.Returns(new DateOnly(2023, 10, 6)); // Friday
        _view.Matricule.Returns("12345");
        _view.Slot.Returns(new Slot(new TimeOnly(9, 0), new TimeOnly(9, 30)));
        _view.Description.Returns("Meeting");
        _view.NbPerson.Returns(5);
        _reservationRequest.IsValidReservation(Arg.Any<Reservation>()).Returns(true);
        _presenter.OnAddEvent();
        _reservationRequest.Received().AddReservation(Arg.Any<Reservation>());
    }

    [Test]
    public void LoadTimeSlotViewModelsForDate_ShouldSetError_WhenWeekend()
    {
        _presenter.LoadTimeSlotViewModelsForDate(new DateOnly(2023, 10, 7)); // Saturday
        Assert.That("Impossible de réserver un week-end" == _view.MyError);
    }

    [Test]
    public void LoadTimeSlotViewModelsForDate_ShouldAddTimeSlotViewModels_WhenNotWeekend()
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
}
