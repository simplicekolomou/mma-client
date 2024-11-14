using Mma.Client.Domains.entities;
using Mma.Client.Domains.Services;

namespace Mma.Client.Domains;

public class MyCalendar : IMyCalendar
{
    private readonly ICalendarRepository _calendarRepository;
    private readonly IWorkingDaySlot _workingDaySlot;

    public MyCalendar(ICalendarRepository calendarRepository, IWorkingDaySlot workingDaySlot)
    {
        _calendarRepository = calendarRepository;
        _workingDaySlot = workingDaySlot;
    }

    public IDictionary<Slot, Availability> BuildCalendar(string idRoom, DateOnly date)
    {
        var roomEvents = _calendarRepository.LoadEventsForRoom(idRoom, date);
        var workingDaySlot = _workingDaySlot.GenerateSlots();
        var result = new Dictionary<Slot, Availability>();
        foreach (var slot in workingDaySlot)
        {
            var isOccupied = false;
            foreach (var myEvent in roomEvents)
            {
                if (slot.IsOverlapping(myEvent.Slot))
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

    public Event VerifyAvailability(string idRoom, DateOnly date, Slot slot)
    {
        var roomEvents = _calendarRepository.LoadEventsForRoom(idRoom, date);
        foreach (var myEvent in roomEvents)
        {
            if (slot.IsOverlapping(myEvent.Slot))
            {
                return new Event(myEvent.IdRoom, myEvent.Date, myEvent.Slot, myEvent.Description, myEvent.User);
            }
        }

        return null;
    }

    public Slot? NextOccupationSlot(string idRoom, DateOnly date, Slot? previousSlot)
    {
        if (previousSlot != null)
        {
            var roomEvents = _calendarRepository.LoadEventsForRoom(idRoom, date);
            foreach (var myEvent in roomEvents)
            {
                if (previousSlot.End < myEvent.Slot.Start)
                {
                    return myEvent.Slot;
                }
            }
        }

        return null;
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
