using Avalonia.Threading;
using Mma.Client.Presentations;
using Timer = System.Threading.Timer;

namespace Mma.Client.Views;

/// <summary>
/// This class is responsible for refreshing the datas of the time slots.
/// </summary>
public class RefreshTimeSlotViewModel
{
    private IMainView _view;
    private Timer? _timer;
    private TimeSlotManager? _timeSlotManager;


    /// <summary>
    /// Initializes a new instance of the <see cref="RefreshTimeSlotViewModel"/> class.
    /// </summary>
    /// <param name="view">The main view.</param>
    /// <param name="timeSlotManager">The time slot manager.</param>
    public RefreshTimeSlotViewModel(IMainView view, TimeSlotManager? timeSlotManager)
    {
        _view = view;
        _timeSlotManager = timeSlotManager;
    }

    /// <summary>
    /// This method starts the refreshing of the time slots.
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
    /// This method refresh the datas of the time slots view model.
    /// </summary>
    public void Refresh()
    {
        Dispatcher.UIThread.InvokeAsync(() =>
        {
            _timeSlotManager?.LoadTimeSlotViewModelsForDate(_view.Date);
        });
    }
}
