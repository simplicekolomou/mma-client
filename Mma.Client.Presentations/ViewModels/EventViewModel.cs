namespace Mma.Client.Presentations.ViewModels;

public class EventViewModel
{
    private readonly string _description;
    private readonly string _slot;

    public string Description => _description;
    public string Slot => _slot;

    public EventViewModel(string description, string slot)
    {
        _description = description;
        _slot = slot;
    }
}
