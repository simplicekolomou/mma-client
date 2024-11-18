using Mma.Client.Domains.entities;
using Mma.Client.Domains.Exceptions;
using Mma.Client.Domains.Services;

namespace Mma.Client.Domains;

/// <summary>
/// Représente une demande de réservation avec des vérifications de validité et des opérations de réservation.
/// </summary>
public class ReservationRequest : IReservationRequest
{
    private readonly IAllUsers _allUsers;
    private readonly IAllRooms _allRooms;
    private readonly IMyCalendar _calendar;
    private readonly ICalendarRepository _calendarRepository;
    private readonly IEventDto _mapper;

    public ReservationRequest(ICalendarRepository repository, IAllUsers allUsers, IAllRooms allRooms, IMyCalendar calendar, IEventDto mapper)
    {
        _calendarRepository = repository;
        _allUsers = allUsers;
        _allRooms = allRooms;
        _calendar = calendar;
        _mapper = mapper;
    }

    /// <summary>
    /// Vérifie si une réservation est valide en fonction de plusieurs critères.
    /// </summary>
    /// <param name="reservation">La réservation à vérifier.</param>
    /// <returns>True si la réservation est valide, sinon false.</returns>
    /// <exception cref="NotFoundUserException">L'utilisateur n'existe pas.</exception>
    /// <exception cref="NotFoundRoomException">La salle n'existe pas.</exception>
    /// <exception cref="OutOfCapacityException">La capacité de la salle est insuffisante.</exception>
    /// <exception cref="OccupiedException">La salle est occupée.</exception>
    public bool IsValidReservation(Reservation reservation)
    {
        Console.WriteLine("Checking reservation validity");
        var calendarMap = _calendar.BuildCalendar(reservation.IdRoom, reservation.Date);
        if (!IsExistingUser(reservation))
        {
            throw new NotFoundUserException("Matricule inconnu");
        }

        if (!IsExistingRoom(reservation))
        {
            throw new NotFoundRoomException("Salle inconnue");
        }

        if (!IsCapacitySufficient(reservation.IdRoom, reservation.NbParticipants))
        {
            throw new OutOfCapacityException("Capacité insuffisante");
        }

        if (!CheckRoomAvailabilityForReservation(calendarMap, reservation.Slot))
        {
            throw new OccupiedException("Salle occupée");
        }

        return true;
    }

    /*private bool IsRoomAvailable(Reservation reservation)
    {
        var calendarMap = _calendar.BuildCalendar(reservation.IdRoom, reservation.Date);
        foreach (var myEvent in calendarMap)
        {
            if (myEvent.Key.Equals(reservation.Slot))
            {
                return false;
            }
        }

        return true;
    }*/

    /// <summary>
    /// Vérifie la disponibilité d'une salle pour une réservation donnée.
    /// </summary>
    /// <param name="slots">Les créneaux horaires disponibles.</param>
    /// <param name="reservationSlot">Le créneau horaire de la réservation.</param>
    /// <returns>True si la salle est disponible, sinon false.</returns>
    private bool CheckRoomAvailabilityForReservation(IDictionary<Slot, Availability> slots, Slot reservationSlot)
    {
        var reservationStartTime = reservationSlot.Start;
        var reservationEndTime = reservationSlot.End;

        foreach (var slot in slots)
        {
            if (IsSlotOverlapping(slot.Key, reservationStartTime, reservationEndTime))
            {
                if (slot.Value != Availability.Available && !IsConsecutiveSlot(slot.Key, reservationStartTime))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>
    /// Vérifie si un créneau horaire chevauche une période donnée.
    /// </summary>
    /// <param name="slot">Le créneau horaire à vérifier.</param>
    /// <param name="start">L'heure de début de la période.</param>
    /// <param name="end">L'heure de fin de la période.</param>
    /// <returns>True si le créneau chevauche la période, sinon false.</returns>
    private bool IsSlotOverlapping(Slot slot, TimeOnly start, TimeOnly end)
    {
        return !(slot.End < start || slot.Start > end);
    }

    private bool IsConsecutiveSlot(Slot slot, TimeOnly reservationStartTime)
    {
        return slot.End.Equals(reservationStartTime);
    }

    /// <summary>
    /// Vérifie si l'utilisateur de la réservation existe.
    /// </summary>
    /// <param name="reservation">La réservation à vérifier.</param>
    /// <returns>True si l'utilisateur existe, sinon false.</returns>
    private bool IsExistingUser(Reservation reservation)
    {
        foreach (User user in _allUsers.GetUsers())
        {
            if (user.Matricule.Equals(reservation.Matricule))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Vérifie si la salle de la réservation existe.
    /// </summary>
    /// <param name="reservation">La réservation à vérifier.</param>
    /// <returns>True si la salle existe, sinon false.</returns>
    /// <exception cref="NotFoundRoomException">La salle n'existe pas.</exception>
    private bool IsExistingRoom(Reservation reservation)
    {
        foreach (Room room in _allRooms.GetRooms())
        {
            if (room.IdRoom.Equals(reservation.IdRoom))
            {
                return true;
            }
        }

        throw new NotFoundRoomException("Salle inconnu");
    }

    /// <summary>
    /// Vérifie si la capacité de la salle est suffisante pour le nombre de participants.
    /// </summary>
    /// <param name="idRoom">L'ID de la salle.</param>
    /// <param name="nbPersonnes">Le nombre de participants.</param>
    /// <returns>True si la capacité est suffisante, sinon false.</returns>
    /// <exception cref="OutOfCapacityException">La capacité de la salle est insuffisante.</exception>
    public bool IsCapacitySufficient(string idRoom, int nbPersonnes)
    {
        Room? room = _allRooms.GetRoomById(idRoom);
        if (room?.Capacity >= nbPersonnes)
        {
            return true;
        }

        throw new OutOfCapacityException("Capacité insuffisante");
    }

    /// <summary>
    /// Ajoute une réservation au calendrier.
    /// </summary>
    /// <param name="reservation">La réservation à ajouter.</param>
    public void AddReservation(Reservation reservation)
    {
        Event eventToAdd = _mapper.ReservationToEvent(reservation);

        _calendarRepository.AddEvent(eventToAdd);
    }
}
