using System.ComponentModel;

namespace Mma.Client.Presentations.ViewModels;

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

    public SlotViewModel(string startTime)
    {
        _startTime = startTime;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
