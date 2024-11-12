using System.ComponentModel;
using Mma.Client.Domains;

namespace Mma.Client.Presentations.ViewModels;

public class TodaysOccupationViewModel : INotifyPropertyChanged
{
    private DateOnly _selectedDate;
    private readonly Func<string, DateOnly, IDictionary<Slot, Availability>> _buildCalendar;
    private readonly string _idRoom;

    public IList<TimeSlotViewModel> TimeSlots { get; private set; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public DateOnly SelectedDate
    {
        get => _selectedDate;
        set
        {
            if (_selectedDate != value)
            {
                _selectedDate = value;
                OnPropertyChanged(nameof(SelectedDate));
                LoadTodaysEventForRoom(_selectedDate);
            }
        }
    }

    public TodaysOccupationViewModel(string idRoom, Func<string, DateOnly, IDictionary<Slot, Availability>> buildCalendar)
    {
        _idRoom = idRoom;
        _buildCalendar = buildCalendar;
        _selectedDate = DateOnly.FromDateTime(DateTime.Today);
        TimeSlots = new List<TimeSlotViewModel>();
        LoadTodaysEventForRoom(_selectedDate);
    }

    private void LoadTodaysEventForRoom(DateOnly date)
    {
        TimeSlots.Clear();
        var slotAvailabilities = _buildCalendar(_idRoom, date);
        foreach (var (slot, availability) in slotAvailabilities)
        {
            TimeSlots.Add(new TimeSlotViewModel(slot, availability));
        }

        OnPropertyChanged(nameof(TimeSlots));
    }

    protected virtual void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
