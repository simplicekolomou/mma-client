using Mma.Client.Domains.entities;
using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Domains;

/// <summary>
/// Représente un calendrier pour gérer les réservations de salles et leur disponibilité.
/// </summary>
public class MyCalendar : IMyCalendar
{
    private readonly ICalendarRepository _calendarRepository;
    private readonly IWorkingDaySlot _workingDaySlot;

    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="MyCalendar"/>.
    /// </summary>
    /// <param name="calendarRepository">Le repository pour les événements du calendrier.</param>
    /// <param name="workingDaySlot">Le générateur de créneaux de jour ouvrable.</param>
    public MyCalendar(ICalendarRepository calendarRepository, IWorkingDaySlot workingDaySlot)
    {
        _calendarRepository = calendarRepository;
        _workingDaySlot = workingDaySlot;
    }

    /// <summary>
    /// Construit un calendrier pour une salle spécifique et une date, indiquant la disponibilité de chaque créneau horaire.
    /// </summary>
    /// <param name="idRoom">L'ID de la salle.</param>
    /// <param name="date">La date pour laquelle construire le calendrier.</param>
    /// <returns>Un dictionnaire avec les créneaux horaires et leur disponibilité.</returns>
    public IDictionary<Slot, Availability> BuildCalendar(string idRoom, DateOnly date)
    {
        var roomReservations = _calendarRepository.LoadEventsForRoom(idRoom, date);
        var workingDaySlot = _workingDaySlot.GenerateSlots();
        var result = new Dictionary<Slot, Availability>();
        foreach (var slot in workingDaySlot)
        {
            var isOccupied = false;
            foreach (var reservation in roomReservations?? Enumerable.Empty<Reservation>())
            {
                if (slot.IsOverlapping(reservation.Slot))
                {
                    result.Add(slot, Availability.Occupied);
                    isOccupied = true;
                    break;
                }
            }

            if (!isOccupied)
            {
                result.Add(slot, Availability.Available);
            }
        }

        return result;
    }

    /// <summary>
    /// Vérifie la disponibilité d'une salle spécifique pour une date et un créneau horaire donnés.
    /// </summary>
    /// <param name="idRoom">L'ID de la salle.</param>
    /// <param name="date">La date à vérifier.</param>
    /// <param name="slot">Le créneau horaire à vérifier.</param>
    /// <returns>Un événement si la salle est occupée, sinon null.</returns>
    public Reservation? VerifyAvailability(string idRoom, DateOnly date, Slot slot)
    {
        var roomReservations = _calendarRepository.LoadEventsForRoom(idRoom, date);
        foreach (var reservation in roomReservations)
        {
            if (slot.IsOverlapping(reservation.Slot))
            {
                return new Reservation(reservation.IdRoom, "", reservation.Date, reservation.Slot, reservation.Description, 0);
            }
        }

        return null;
    }

    /// <summary>
    /// Obtient le prochain créneau d'occupation pour une salle à une date spécifiques.
    /// </summary>
    /// <param name="idRoom">L'ID de la salle.</param>
    /// <param name="date">La date à vérifier.</param>
    /// <param name="previousSlot">Le créneau horaire précédent.</param>
    /// <returns>Le prochain créneau d'occupation sous forme de chaîne, ou null s'il n'y a plus de créneaux.</returns>
    public string? NextOccupationSlot(string idRoom, DateOnly date, Slot? previousSlot)
    {
        if (previousSlot == null)
        {
            return null;
        }

        var nextSlot = GetNextAvailableSlot(idRoom, date, previousSlot);
        if (nextSlot != null)
        {
            return nextSlot.ToString();
        }

        if (IsEndOfDay(idRoom, date, previousSlot))
        {
            return "Fin de la journée";
        }

        return null;
    }

    private Slot? GetNextAvailableSlot(string idRoom, DateOnly date, Slot previousSlot)
    {
        var roomEvents = _calendarRepository.LoadEventsForRoom(idRoom, date);
        foreach (var myEvent in roomEvents)
        {
            if (previousSlot.End <= myEvent.Slot.Start)
            {
                return myEvent.Slot;
            }
        }

        return null;
    }

    private bool IsEndOfDay(string idRoom, DateOnly date, Slot slot)
    {
        if(!IsWorkingSlot(slot))
        {
            return false;
        }

        TimeOnly endTime = new TimeOnly(17, 0);
        var currentReservation = VerifyAvailability(idRoom, date, slot);
        return slot.End >= endTime || (currentReservation != null && currentReservation.Slot.End >= endTime);
    }

    private bool IsWorkingSlot(Slot slot)
    {
        TimeOnly startTime = new TimeOnly(8, 0);
        TimeOnly endTime = new TimeOnly(17, 0);
        return (slot.Start >= startTime && slot.Start < endTime)  && (slot.End > startTime && slot.End <= endTime);
    }

    /// <summary>
    /// Vérifie si une salle est disponible pour un créneau horaire et une date spécifiques.
    /// </summary>
    /// <param name="idRoom">L'ID de la salle.</param>
    /// <param name="slot">Le créneau horaire à vérifier.</param>
    /// <param name="date">La date à vérifier.</param>
    /// <returns>True si la salle est disponible, sinon false.</returns>
    public bool IsRoomAvailable(string idRoom, Slot slot, DateOnly date)
    {
        var roomEvents = _calendarRepository.LoadEventsForRoom(idRoom, date);

        foreach (var myEvent in roomEvents)
        {
            if (slot.Equals(myEvent.Slot))
            {
                return false;
            }
        }

        return true;
    }
}
