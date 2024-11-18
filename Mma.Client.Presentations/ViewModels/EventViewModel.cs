namespace Mma.Client.Presentations.ViewModels;

/// <summary>
/// Représente le modèle de vue pour un événement.
/// </summary>
public class EventViewModel
{
    private readonly string _description;
    private readonly string _slot;
    private readonly string _nextEventSlot;

    public string Description => _description;

    public string Slot => _slot;

    public string NextEventSlot => _nextEventSlot;

    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="EventViewModel"/>.
    /// </summary>
    /// <param name="description">La description de l'événement.</param>
    /// <param name="slot">Le créneau horaire de l'événement.</param>
    /// <param name="nextEventSlot">Le créneau horaire du prochain événement.</param>
    public EventViewModel(string description, string slot, string nextEventSlot)
    {
        _description = description;
        _slot = slot;
        _nextEventSlot = nextEventSlot;
    }
}
