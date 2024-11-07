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

    public IDictionary<Slot, bool> BuildCalendar(string idRoom, DateOnly date)
    {
        var roomEvents = _calendarRepository.LoadEventsForRoom(idRoom, date);
        var workingDaySlot = _workingDaySlot.GenerateSlots();

        var result = new Dictionary<Slot, bool>();

        foreach (var slot in workingDaySlot)
        {
            foreach (var myEvent in roomEvents)
            {
                if(slot.Equals(myEvent.Slot))
                {
                    result.Add(slot, false);
                }
                else
                {
                    result.Add(slot, true);
                }
            }
        }

        return result;
    }

    public (ReservationInfos?, string?) VerifyAvailability(string idRoom, DateOnly date)
    {
        var startTime = AdaptSlots(TimeOnly.FromDateTime(DateTime.Now));
        var endTime = startTime.AddMinutes(30);

        var slot = new Slot(startTime, endTime);
        var roomEvents = _calendarRepository.LoadEventsForRoom(idRoom, date);
        ReservationInfos? actualAvailability = null;
        foreach (var myEvent in roomEvents)
        {
            if (slot.Equals(myEvent.Slot))
            {
                actualAvailability = new ReservationInfos(myEvent.IdRoom, myEvent.User, myEvent.Description, myEvent.Date, myEvent.Slot);
                break;
            }
        }

        string nextOccupation = NextOccupation(idRoom, actualAvailability?.Slot ?? null, date);
        return (actualAvailability, nextOccupation);
    }

    private string NextOccupation(string idRoom, Slot? previousSlot, DateOnly date)
    {
        if (previousSlot != null)
        {
            var roomEvents = _calendarRepository.LoadEventsForRoom(idRoom, date);
            foreach (var myEvent in roomEvents)
            {
                if (previousSlot.End < myEvent.Slot.Start)
                {
                    return myEvent.Slot.ToString();
                }
            }
        }

        return string.Empty;
    }

    private TimeOnly AdaptSlots(TimeOnly time) => time.Minute < 30 ? new TimeOnly(time.Hour, 0) : new TimeOnly(time.Hour, 30);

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
