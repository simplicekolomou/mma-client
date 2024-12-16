using Mma.Client.Domains;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Exceptions;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Presentations;

/// <summary>
/// This class is responsible for managing the reservation process.
/// </summary>
public class ReservationManager : IReservationManager
{
    private readonly IReservationRequest _reservationRequest;
    private readonly IMainView _view;
    private readonly string _idRoom;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReservationManager"/> class.
    /// </summary>
    /// <param name="reservationRequest">The reservation request.</param>
    /// <param name="view">The main view.</param>
    /// <param name="idRoom">The id of room.</param>
    public ReservationManager(IReservationRequest reservationRequest, IMainView view, string idRoom)
    {
        _reservationRequest = reservationRequest;
        _view = view;
        _idRoom = idRoom;
    }

    public void ProcessReservation()
    {
        if (IsWeekend(_view.ReservationDate) || !IsWorkingSlot(_view.Slot))
        {
            _view.MyError = "Impossible de réserver un week-end";
            return;
        }

        _view.MyError = string.Empty;
        var reservation = new Reservation(_idRoom, _view.Matricule, _view.ReservationDate, _view.Slot, _view.ReservationDescription, _view.NbPerson);
        ISet<int> services = _view.GetToggleKeys();
        AddReservationIfValid(reservation, services);
    }

    private void AddReservationIfValid(Reservation reservation, ISet<int> services)
    {
        try
        {
            if (_reservationRequest.IsValidReservation(reservation))
            {
                _reservationRequest.AddReservation(reservation, services);
            }
        }
        catch (Exception e) when (e is NotFoundUserException or NotFoundRoomException or OutOfCapacityException or OccupiedException or NotAValidSlotException)
        {
            _view.MyError = e.Message;
        }
    }

    public bool IsWorkingSlot(Slot slot) => slot.Start.Hour >= 8 && slot.End.Hour <= 17;

    public bool IsWeekend(DateOnly date) => date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
}
