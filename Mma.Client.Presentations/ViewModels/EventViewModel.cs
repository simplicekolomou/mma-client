namespace Mma.Client.Presentations.ViewModels;

public class EventViewModel
{
    private readonly string _description;
    private readonly string _slot;
    private readonly string _nextEventSlot;
    private DateOnly _date;

    public string Description => _description;
    public string Slot => _slot;
    public string NextEventSlot => _nextEventSlot;

    public EventViewModel(string description, string slot, string nextEventSlot)
    {
        _description = description;
        _slot = slot;
        _nextEventSlot = nextEventSlot;
    }
    public DateOnly Date
    {
        get => _date;
        set => _date = value;
    }
}
