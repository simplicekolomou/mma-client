using System.ComponentModel;
using Mma.Client.Domains;

namespace Mma.Client.Presentations.ViewModels;

public class TimeSlotViewModel : INotifyPropertyChanged
{
    private string _slotStart;
    private Availability _availability;

    public string Slot
    {
        get => _slotStart;
        set
        {
            if (_slotStart != value)
            {
                _slotStart = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Slot)));
            }
        }
    }

    public Availability Availability
    {
        get => _availability;
        set
        {
            if (_availability != value)
            {
                _availability = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Availability)));
            }
        }
    }

    public TimeSlotViewModel(string slot, Availability availability)
    {
        _slotStart = slot;
        _availability = availability;
    }

    public string Color => Availability switch
    {
        Availability.Available => "#08fca4",
        Availability.Occupied => "#f905a3",
        _ => "#000000"
    };

    public event PropertyChangedEventHandler? PropertyChanged;
}
