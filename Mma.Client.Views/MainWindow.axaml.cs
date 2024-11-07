using System.Collections.ObjectModel;
using Avalonia.Controls;
using Mma.Client.Domains;
using Mma.Client.Presentations;
using Serilog;

namespace Mma.Client.Views;

public partial class MainWindow : Window, IMainView
{
    public ILogger? Logger { get; init; }
    public MainPresenter? Presenter { get; set; }

    public string Matricule { get; set; }
    public string IdRoom { get; set; }
    public DateOnly Date { get; set; }

    public Slot Slot { get; set; }

    public int NbPersonnes { get; set; }

    public string Description { get; set; }

    public IReadOnlyList<EventViewModel> EventItems { get; set; }


    public IReadOnlyList<SlotViewModel> SlotViewModel { get; set; }

    public event EventHandler<EventArgs>? ActualOccupationDisplayed;

    public event EventHandler<EventArgs>? ReservationDisplayed;

    private readonly ObservableCollection<EventViewModel> _eventItems = new()
    {
        //MainPresenter?.LoadEvents();
    };


    public MainWindow()
    {
        InitializeComponent();
        OccupationDatePicker.SelectedDate = DateTime.Now;
        StartTimePicker.SelectedTime = DateTime.Now.TimeOfDay;
        EndTimePicker.SelectedTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromMinutes(30));
        ReservationDatePicker.SelectedDate = DateTime.Now;
    }
}
