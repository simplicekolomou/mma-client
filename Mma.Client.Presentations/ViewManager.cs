using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations;

public class ViewManager
{
    private readonly IMainView _view;

    public ViewManager(IMainView view)
    {
        _view = view;
    }

    public void SetEventViewModel(IEventViewModel eventViewModel)
    {
        _view.EventViewModel = eventViewModel;
        _view.Description = eventViewModel.Description;
    }

    public void SetTimeSlotViewModels(IList<TimeSlotViewModel> timeSlotViewModels)
    {
        _view.TimeSlotViewModels = timeSlotViewModels;
    }

    public void ClearView()
    {
        _view.ReservationDescription = string.Empty;
        _view.NbPerson = 1;
        _view.Matricule = string.Empty;
    }

    public void ShowError(string message)
    {
        _view.MyError = message;
    }

    public void ClearError()
    {
        _view.MyError = string.Empty;
    }
}
