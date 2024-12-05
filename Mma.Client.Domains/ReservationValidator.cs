using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Exceptions;

namespace Mma.Client.Domains;

/// <summary>
/// Représente une demande de réservation avec des vérifications de validité et des opérations de réservation.
/// </summary>
public class ReservationValidator
{
    private readonly UserValidator _userValidator;
    private readonly RoomValidator _roomValidator;
    private readonly CapacityValidator _capacityValidator;
    private readonly AvailabilityValidator _availabilityValidator;

    public ReservationValidator(UserValidator userValidator, RoomValidator roomValidator, CapacityValidator capacityValidator, AvailabilityValidator availabilityValidator)
    {
        _userValidator = userValidator;
        _roomValidator = roomValidator;
        _capacityValidator = capacityValidator;
        _availabilityValidator = availabilityValidator;
    }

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
        var calendarMap = _availabilityValidator.GetCalendar().BuildCalendar(reservation.IdRoom, reservation.Date);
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

    public bool IsWorkingSlot(Slot slot) => slot.Start.Hour >= 8 && slot.End.Hour <= 17;
}
