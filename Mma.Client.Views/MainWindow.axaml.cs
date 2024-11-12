using System.Collections.ObjectModel;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Mma.Client.Domains;
using Mma.Client.Presentations;
using Mma.Client.Presentations.ViewModels;
using Serilog;

namespace Mma.Client.Views;

public partial class MainWindow : Window, IMainView, INotifyPropertyChanged
{
    private readonly ILogger? Logger = Log.ForContext<MainWindow>();
    private readonly ObservableCollection<TodaysOccupationViewModel> _todaysOccupationViewModels = new();
    private string _hexColor = "";
    private EventViewModel _eventViewModel = null;
    private RoomViewModel _roomViewModel = null;
    private string _idRoom = "";
    public string TodayOccupationHexColor
    {
        get => _hexColor;
        set
        {
            _hexColor = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TodayOccupationHexColor)));
        }
    }

    public EventViewModel EventViewModel
    {
        get => _eventViewModel;
        set =>_eventViewModel = value;
    }

    public RoomViewModel RoomViewModel
    {
        get => _roomViewModel;
        set => _roomViewModel = value;
    }
    public IReadOnlyList<TodaysOccupationViewModel> TodaysOccupationViewModels
    {
        get => _todaysOccupationViewModels;
        set
        {
            _todaysOccupationViewModels.Clear();
            foreach(var result in value)
            {
                _todaysOccupationViewModels.Add(result);
            }
        }
    }


    public MainWindow()
    {
        InitializeComponent();
        OccupationDatePicker.SelectedDate = DateTime.Now;
        StartTimePicker.SelectedTime = DateTime.Now.TimeOfDay;
        EndTimePicker.SelectedTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromMinutes(30));
        ReservationDatePicker.SelectedDate = DateTime.Now;
        RoomIdLabel.Text = IdRoom;
        RoomNameLabel.Text = NameRoom;
    }

    public MainPresenter? MainPresenter
    {
        get => DataContext as MainPresenter;
        set => DataContext = value;
    }

    public string Matricule
    {
        get => MatriculeTextBox.Text ?? string.Empty;
        set => MatriculeTextBox.Text = value;
    }

    public string IdRoom
    {
        get => RoomIdLabel.Text;
        set=> RoomIdLabel.Text = value;
    }

    public string NameRoom
    {
        get => RoomNameLabel.Text;
        set => RoomNameLabel.Text = value;
    }

    public DateOnly Date
    {
        get => DateOnly.FromDateTime(OccupationDatePicker.SelectedDate.GetValueOrDefault().Date);
        set => OccupationDatePicker.SelectedDate = value.ToDateTime(TimeOnly.MinValue);
    }

    public IReadOnlyList<TodaysOccupationViewModel> TodaysOccupations { get; set; }
    public TodaysOccupationViewModel TodayOccupation { get; set; }
    public ActualRoomOccupationViewModel ActualRoomOccupation { get; set; }

    public Slot Slot
    {
        get => new Slot(TimeOnly.FromTimeSpan(StartTimePicker.SelectedTime.GetValueOrDefault()), TimeOnly.FromTimeSpan(EndTimePicker.SelectedTime.GetValueOrDefault()));
        set
        {
            StartTimePicker.SelectedTime = value.Start.ToTimeSpan();
            EndTimePicker.SelectedTime = value.End.ToTimeSpan();
        }
    }

    public int NbPersonnes
    {
        get => (int)NbPersonneInput.Value;
        set => NbPersonneInput.Value = value;
    }

    public string Description
    {
        get => DescriptionTextBox.Text ?? string.Empty;
        set => DescriptionTextBox.Text = value;
    }

    //Les événements
    public event EventHandler<EventArgs>? LoadCalendar;
    public event EventHandler<EventArgs>? LoadActualEvent;
    public event EventHandler<EventArgs>? AddEvent;
    private void OnReserver_Clicked(object? sender, RoutedEventArgs e)
    {
        AddEvent?.Invoke(this, EventArgs.Empty);
    }
    public new event PropertyChangedEventHandler? PropertyChanged;
}
