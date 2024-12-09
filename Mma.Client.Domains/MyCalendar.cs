using Mma.Client.Domains.Entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Domains;

/// <summary>
/// This class represents a calendar for a specific room.
/// </summary>
public class MyCalendar : IMyCalendar
{
    private readonly ICalendarRepository _calendarRepository;
    private readonly IWorkingDaySlot _workingDaySlot;

    /// <summary>
    /// Initializes a new instance of the <see cref="MyCalendar"/> class.
    /// </summary>
    /// <param name="calendarRepository">The repository for calendar reservations.</param>
    /// <param name="workingDaySlot">The workday slot generator.</param>
    public MyCalendar(ICalendarRepository calendarRepository, IWorkingDaySlot workingDaySlot)
    {
        _calendarRepository = calendarRepository;
        _workingDaySlot = workingDaySlot;
    }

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

    public Reservation? VerifyAvailability(string idRoom, DateOnly date, Slot slot)
    {
        var roomReservations = _calendarRepository.LoadEventsForRoom(idRoom, date);
        foreach (var reservation in roomReservations)
        {
            if (slot.IsOverlapping(reservation.Slot))
            {
                return new Reservation(reservation.IdRoom, reservation.Matricule, reservation.Date, reservation.Slot, reservation.Description, reservation.NbParticipants);
            }
        }

        return null;
    }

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
