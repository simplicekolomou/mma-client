using Mma.Client.Domains.Services;
using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations;

public class TimeSlotManager
{
    private readonly IMyCalendar _myCalendar;
    private readonly IMainView _view;
    private readonly string _idRoom;

    public TimeSlotManager(IMyCalendar myCalendar, IMainView view, string idRoom)
    {
        _myCalendar = myCalendar;
        _view = view;
        _idRoom = idRoom;
    }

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
