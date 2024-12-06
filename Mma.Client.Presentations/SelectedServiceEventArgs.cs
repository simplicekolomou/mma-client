namespace Mma.Client.Presentations;

public class SelectedServiceEventArgs : EventArgs
{
    public ISet<int> SelectedServices { get; }

    public SelectedServiceEventArgs(ISet<int> selectedServices)
    {
        SelectedServices = selectedServices;
    }
}
