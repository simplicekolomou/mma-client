using Mma.Client.Presentations;
using Mma.Client.Presentations.ViewModels;
using Timer = System.Threading.Timer;

namespace Mma.Client.Views;

public class RefreshView
{
    private IMainView _view;
    private Timer _timer;
    private MainPresenter? _presenter;
    public RefreshView(IMainView view, MainPresenter? presenter)
    {
        _view = view;
        _presenter = presenter;
    }

    public void StartRefreshing()
    {
        _timer = new Timer(OnTimeEvent, null, 0, 5000);
    }

    private void OnTimeEvent(object state)
    {
        Refresh();
    }

    public void Refresh()
    {
        Console.WriteLine("Refreshing...");
        _presenter?.Launch();
    }
}
