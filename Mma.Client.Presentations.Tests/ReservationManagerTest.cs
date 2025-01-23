using Mma.Client.Domains;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Exceptions;
using Mma.Client.Domains.Ports;
using Mma.Client.Presentations.ViewModels;
using NSubstitute;

namespace Mma.Client.Presentations.Tests;

[TestFixture]
[TestOf(typeof(ReservationManager))]
public class ReservationManagerTest
{
    private IReservationRequest _reservationRequest;
    private IMainView _view;
    private ReservationManager _reservationManager;

    [SetUp]
    public void SetUp()
    {
        _reservationRequest = Substitute.For<IReservationRequest>();
        _view = Substitute.For<IMainView>();
        _reservationManager = new ReservationManager(_reservationRequest, _view, "R001");
    }

    [Test]
    public void Should_set_error_when_weekend()
    {
        // Arrange
        _view.ReservationDate.Returns(new DateOnly(2024, 12, 14)); // Saturday

        // Act
        _reservationManager.ProcessReservation();

        // Assert
        Assert.That(_view.MyError.Equals("Impossible de réserver un week-end"));
    }

    [Test]
    public void Should_set_error_when_not_workingSlot()
    {
        // Arrange
        _view.ReservationDate.Returns(new DateOnly(2023, 10, 7)); // Saturday
        _view.Slot.Returns(new SlotViewModel(new TimeOnly(18, 0), new TimeOnly(19, 0)));

        // Act
        _reservationManager.ProcessReservation();

        // Assert
        Assert.That(_view.MyError.Equals("Impossible de réserver un week-end"));
    }

    [Test]
    public void Should_add_reservation_when_valid()
    {
        // Arrange
        _view.ReservationDate.Returns(new DateOnly(2024, 12, 20)); // Friday
        _view.Slot.Returns(new SlotViewModel(new TimeOnly(9, 0), new TimeOnly(10, 0))); // Within working hours
        _view.Matricule.Returns("12345");
        _view.ReservationDescription.Returns("Meeting");
        _view.NbPerson.Returns(5);
        _view.GetToggleKeys().Returns(new HashSet<int> { 1, 2 });
        var reservation = new Reservation("R001", "12345", new DateOnly(2024, 12, 20), new Slot(new TimeOnly(9, 0), new TimeOnly(10, 0)), "Meeting", 5);
        _reservationRequest.IsValidReservation(reservation).Returns(true);

        // Act
        _reservationManager.ProcessReservation();

        // Assert
        _reservationRequest.Received(1).AddReservation(reservation, Arg.Is<ISet<int>>(s => s.SetEquals(new HashSet<int> { 1, 2 })));
    }

    [Test]
    public void Should_set_error_when_exception_thrown()
    {
        // Arrange
        _view.ReservationDate.Returns(new DateOnly(2023, 10, 6)); // Friday
        _view.Slot.Returns(new SlotViewModel(new TimeOnly(9, 0), new TimeOnly(10, 0))); // Within working hours
        _view.Matricule.Returns("12345");
        _view.ReservationDescription.Returns("Meeting");
        _view.NbPerson.Returns(5);
        _view.GetToggleKeys().Returns(new HashSet<int> { 1, 2 });
        var reservation = new Reservation("R001", "12345", new DateOnly(2023, 10, 6), new Slot(new TimeOnly(9, 0), new TimeOnly(10, 0)), "Meeting", 5);
        _reservationRequest.IsValidReservation(reservation).Returns(true);
        _reservationRequest.When(r => r.AddReservation(reservation, Arg.Any<ISet<int>>())).Do(_ => { throw new NotFoundUserException("User not found"); });

        // Act
        _reservationManager.ProcessReservation();

        // Assert
        Assert.That(_view.MyError.Equals("User not found"));
    }
}
