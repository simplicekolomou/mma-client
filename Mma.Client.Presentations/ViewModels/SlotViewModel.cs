using System.ComponentModel;

namespace Mma.Client.Presentations.ViewModels;

/// <summary>
/// ViewModel pour représenter un créneau horaire avec une heure de début.
/// </summary>
public class SlotViewModel : INotifyPropertyChanged
{
    private string _startTime;

    public string StartTime
    {
        get => _startTime;
        set
        {
            if (_startTime != value)
            {
                _startTime = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(StartTime)));
            }
        }
    }

    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="SlotViewMel"/>.
    /// </summary>
    /// <param name="startTime">L'heure de début.</param>
    public SlotViewModel(string startTime)
    {
        _startTime = startTime;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
