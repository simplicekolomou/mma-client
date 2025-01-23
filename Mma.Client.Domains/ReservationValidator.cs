using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Exceptions;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Domains;

/// <summary>
///This class represents a reservation validator.
/// </summary>
public class ReservationValidator
{
    private readonly UserValidator _userValidator;
    private readonly RoomValidator _roomValidator;
    private readonly CapacityValidator _capacityValidator;
    private readonly AvailabilityValidator _availabilityValidator;
    private readonly IMyCalendar _myCalendar;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReservationValidator"/> class.
    /// </summary>
    /// Constructor.
    /// <param name="userValidator">The user validator.</param>
    /// <param name="roomValidator">The room validator.</param>
    /// <param name="capacityValidator">The room capacity validator.</param>
    /// <param name="availabilityValidator">The room availability validator.</param>
    /// <param name="myCalendar">The calendar.</param>
    public ReservationValidator(UserValidator userValidator, RoomValidator roomValidator, CapacityValidator capacityValidator, AvailabilityValidator availabilityValidator, IMyCalendar myCalendar)
    {
        _userValidator = userValidator;
        _roomValidator = roomValidator;
        _capacityValidator = capacityValidator;
        _availabilityValidator = availabilityValidator;
        _myCalendar = myCalendar;
    }

    /// <summary>
    /// This method validates a reservation.
    /// </summary>
    /// <param name="reservation">The reservation to be validated.</param>
    /// <returns>Returns true if the reservation is valid, false otherwise.</returns>
    public bool IsValidReservation(Reservation reservation)
    {
        ValidateUser(reservation);
        ValidateRoom(reservation);
        ValidateCapacity(reservation);
        ValidateAvailability(reservation);
        ValidateSlot(reservation);

        return true;
    }

    private void ValidateUser(Reservation reservation)
    {
        if (!_userValidator.IsExistingUser(reservation))
        {
            throw new NotFoundUserException("Matricule inconnu");
        }
    }

    private void ValidateRoom(Reservation reservation)
    {
        if (!_roomValidator.IsExistingRoom(reservation))
        {
            throw new NotFoundRoomException("Salle inconnue");
        }
    }

    private void ValidateCapacity(Reservation reservation)
    {
        if (!_capacityValidator.IsCapacitySufficient(reservation.IdRoom, reservation.NbParticipants))
        {
            throw new OutOfCapacityException("Capacité insuffisante");
        }
    }

    private void ValidateAvailability(Reservation reservation)
    {
        var calendarMap = _myCalendar.BuildCalendar(reservation.IdRoom, reservation.Date);
        if (!_availabilityValidator.CheckRoomAvailabilityForReservation(calendarMap, reservation.Slot))
        {
            throw new OccupiedException("Salle occupée");
        }
    }

    private void ValidateSlot(Reservation reservation)
    {
        if (!IsWorkingSlot(reservation.Slot))
        {
            throw new NotAValidSlotException("Créneau non valide");
        }
    }

    /// <summary>
    /// This method checks if the slot is between 8h and 17h.
    /// </summary>
    /// <param name="slot">The slot to be checked.</param>
    /// <returns>Returns true if the slot is between 8h and 17h, false otherwise.</returns>
    public bool IsWorkingSlot(Slot slot) => slot.Start.Hour >= 8 && slot.End.Hour <= 17;
}
