using Avalonia.Threading;
using Mma.Client.Presentations;
using Timer = System.Threading.Timer;

namespace Mma.Client.Views;

/// <summary>
/// Classe responsable de la vue de rafraîchissement.
/// </summary>
public class RefreshTimeSlotViewModel
{
    private IMainView _view;
    private Timer? _timer;
    private TimeSlotManager? _timeSlotManager;


    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="RefreshTimeSlotViewModel"/>.
    /// </summary>
    /// <param name="view">L'interface de la vue principale.</param>
    /// <param name="timeSlotManager">Le time slot manager.</param>
    public RefreshTimeSlotViewModel(IMainView view, TimeSlotManager? timeSlotManager)
    {
        _view = view;
        _timeSlotManager = timeSlotManager;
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
            _timeSlotManager?.LoadTimeSlotViewModelsForDate(_view.Date);
        });
    }
}
