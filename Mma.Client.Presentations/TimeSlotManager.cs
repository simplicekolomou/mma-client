using Mma.Client.Domains.Ports;
using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations;

/// <summary>
/// This class is responsible for managing the time slots for a given date.
/// </summary>
public class TimeSlotManager
{
    private readonly IMyCalendar _myCalendar;
    private readonly IMainView _view;
    private readonly string _idRoom;

    /// <summary>
    /// Initializes a new instance of the <see cref="TimeSlotManager"/> class.
    /// </summary>
    /// <param name="myCalendar">The calendar.</param>
    /// <param name="view">The main view.</param>
    /// <param name="idRoom">The id of room.</param>
    public TimeSlotManager(IMyCalendar myCalendar, IMainView view, string idRoom)
    {
        _myCalendar = myCalendar;
        _view = view;
        _idRoom = idRoom;
    }

    /// <summary>
    /// This method loads the time slot view models for a given date.
    /// </summary>
    /// <param name="date">The date of time slot.</param>
    public void LoadTimeSlotViewModelsForDate(DateOnly date)
    {
        if (IsWeekend(date))
        {
            _view.MyError = "Impossible de réserver un week-end";
            return;
        }

        _view.MyError = string.Empty;
        var slotsAvailabilities = _myCalendar.BuildCalendar(_idRoom, date);
        _view.TimeSlotViewModels.Clear();
        foreach (var slot in slotsAvailabilities)
        {
            _view.TimeSlotViewModels.Add(new TimeSlotViewModel(slot.Key.Start.ToString(), slot.Value));
        }
    }

    private bool IsWeekend(DateOnly date) => date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
}
