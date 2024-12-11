using System.ComponentModel;
using Mma.Client.Domains;

namespace Mma.Client.Presentations.ViewModels;

/// <summary>
/// This class represents the view model of a time slot.
/// </summary>
public class TimeSlotViewModel : INotifyPropertyChanged
{
    private string _slotStart;
    private Availability _availability;
    private DateOnly _date;

    /// <summary>
    /// Gets or sets the slot.
    /// </summary>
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

    /// <summary>
    /// Gets or sets the availability of the time slot.
    /// </summary>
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

    /// <summary>
    /// Gets or sets the date of the time slot.
    /// </summary>
    public DateOnly Date
    {
        get => _date;
        set
        {
            if (_date != value)
            {
                _date = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Date)));
            }
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TimeSlotViewModel"/> class.
    /// </summary>
    /// <param name="slot">The time slot.</param>
    /// <param name="availability">The availability of time slot.</param>
    public TimeSlotViewModel(string slot, Availability availability)
    {
        _slotStart = slot;
        _availability = availability;
    }

    /// <summary>
    /// Gets the color of the time slot.
    /// </summary>
    public string Color => Availability switch
    {
        Availability.Available => "#08fca4",
        Availability.Occupied => "#f905a3",
        Availability.Inactive => "#ADD8E6",
        _ => "#000000"
    };

    /// <summary>
    /// This event is raised when a property value changes.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;
}
