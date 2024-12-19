using Avalonia.Threading;
using Mma.Client.Presentations;
using Timer = System.Threading.Timer;

namespace Mma.Client.Views;

/// <summary>
/// This class is responsible for refreshing the datas of the time slots.
/// </summary>
public class VeiwRefresher
{
    private IMainView _view;
    private EventViewModelManager _eventViewModelManager;
    private MainPresenter _mainPresenter;

    private Timer? _timer;


    /// <summary>
    /// Initializes a new instance of the <see cref="VeiwRefresher"/> class.
    /// </summary>
    /// <param name="view">The main view.</param>
    /// <param name="timeSlotManager">The time slot manager.</param>
    public VeiwRefresher(IMainView view, MainPresenter mainPresenter, EventViewModelManager eventViewModelManager)
    {
        _view = view;
        _mainPresenter = mainPresenter;
        _eventViewModelManager = eventViewModelManager;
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
            _mainPresenter.LoadTimeSlotViewModelsForDate(_view.Date);
            _eventViewModelManager.InitializeEventViewModel();
        });
    }
}
