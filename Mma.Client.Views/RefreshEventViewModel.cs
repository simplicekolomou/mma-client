using Avalonia.Threading;
using Mma.Client.Presentations;

namespace Mma.Client.Views;

/// <summary>
/// This class is responsible for refreshing the view.
/// </summary>
public class RefreshEventViewModel
{
    private Timer? _timer;
    private EventViewModelManager _eventViewModelManager;

    /// <summary>
    /// Initializes a new instance of the <see cref="RefreshEventViewModel"/> class.
    /// </summary>
    /// <param name="eventViewModelManager">The event view model manager.</param>
    public RefreshEventViewModel(EventViewModelManager eventViewModelManager)
    {
        _eventViewModelManager = eventViewModelManager;
    }

    /// <summary>
    /// This method starts the refreshing process.
    /// </summary>
    public void StartRefreshing()
    {
        _timer = new Timer(OnTimeEvent, null, 0, 5000);
    }

    private void OnTimeEvent(object state)
    {
        Refresh();
    }

    /// <summary>
    /// This method refresh the data of event view model.
    /// </summary>
    public void Refresh()
    {
        Dispatcher.UIThread.InvokeAsync(() =>
        {
            _eventViewModelManager.InitializeEventViewModel();
        });
    }
}
