namespace Mma.Client.Presentations.ViewModels;

public interface IEventViewModel
{
    string Description { get; }

    string Slot { get; }

    string NextEventSlot { get; }
}
