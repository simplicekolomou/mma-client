using Mma.Client.Domains;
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

    public DateOnly ReservationDate => _view.ReservationDate;

    public Slot Slot => _view.Slot;

    public string Matricule => _view.Matricule;

    public string ReservationDescription => _view.ReservationDescription;

    public int NbPerson => _view.NbPerson;

    public ISet<int> GetToggleKeys() => _view.GetToggleKeys();
}
