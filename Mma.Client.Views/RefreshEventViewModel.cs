using Avalonia.Threading;
using Mma.Client.Presentations;

namespace Mma.Client.Views;

public class RefreshEventViewModel
{
    private Timer? _timer;
    private EventViewModelManager _eventViewModelManager;

    public RefreshEventViewModel(EventViewModelManager eventViewModelManager)
    {
        _eventViewModelManager = eventViewModelManager;
    }

    /// <summary>
    /// Démarre le rafraîchissement périodique.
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
    /// Rafraîchit la vue.
    /// </summary>
    public void Refresh()
    {
        Dispatcher.UIThread.InvokeAsync(() =>
        {
            _eventViewModelManager.InitializeEventViewModel();
        });
    }
}
