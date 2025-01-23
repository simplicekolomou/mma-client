namespace Mma.Client.Presentations.ViewModels;

public class SlotViewModel
{
    private TimeOnly _start;
    private TimeOnly _end;

    public SlotViewModel(TimeOnly start, TimeOnly end)
    {
        _start = start;
        _end = end;
    }

    public TimeOnly Start
    {
        get => _start;
        set
        {
            if (!_start.Equals(value))
            {
                _start = value;
            }
        }
    }

    public TimeOnly End
    {
        get => _end;
        set
        {
            if (!_end.Equals(value))
            {
                _end = value;
            }
        }
    }
}
