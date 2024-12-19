namespace Mma.Client.Presentations.ViewModels;

/// <summary>
/// This class represents the view model of an event.
/// </summary>
public class EventViewModel : IEventViewModel
{
    private readonly string _description;
    private readonly string _slot;
    private readonly string _nextEventSlot;

    public string Description => _description;

    public string Slot => _slot;

    public string NextEventSlot => _nextEventSlot;

    /// <summary>
    /// Initializes a new instance of the <see cref="EventViewModel"/> class.
    /// </summary>
    /// <param name="description">The description of event.</param>
    /// <param name="slot">The event of event.</param>
    /// <param name="nextEventSlot">The slot of next event.</param>
    public EventViewModel(string description, string slot, string nextEventSlot)
    {
        _description = description;
        _slot = slot;
        _nextEventSlot = nextEventSlot;
    }
}
