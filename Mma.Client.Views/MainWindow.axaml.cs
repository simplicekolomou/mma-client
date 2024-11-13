using System.Collections.ObjectModel;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Mma.Client.Domains;
using Mma.Client.Presentations;
using Mma.Client.Presentations.ViewModels;
using Serilog;

namespace Mma.Client.Views;

#pragma warning disable HE0003 // Too Many Fields
public partial class MainWindow : Window, IMainView, INotifyPropertyChanged
{
    private readonly ILogger? Logger = Log.ForContext<MainWindow>();
    private string _hexColor = "";
    private EventViewModel _eventViewModel = null;
    private RoomViewModel _roomViewModel = null;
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
        set
        {
            _eventViewModel = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(EventViewModel)));
        }
    }

    public RoomViewModel RoomViewModel
    {
        get => _roomViewModel;
        set
        {
            _roomViewModel = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(RoomViewModel)));
        }
    }

    public MainWindow()
    {
        InitializeComponent();

        OccupationDatePicker.SelectedDate = DateTime.Now;
        StartTimePicker.SelectedTime = DateTime.Now.TimeOfDay;
        EndTimePicker.SelectedTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromMinutes(30));
        ReservationDatePicker.SelectedDate = DateTime.Now;

        TodayTextBlock.Text = DateTime.Now.ToString("dddd dd MMMM", new System.Globalization.CultureInfo("fr-FR"))+", ";
        ActualSlotTextBlock.Text = AdaptSlot(TimeOnly.FromDateTime(DateTime.Now)).ToString("HH:mm");
    }
    private TimeOnly AdaptSlot(TimeOnly time) => time.Minute < 30 ? new TimeOnly(time.Hour, 0) : new TimeOnly(time.Hour, 30);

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
        set => RoomIdLabel.Text = value;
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

    public Slot ActualSlot
    {
        get;
        set;
    }

    public DateOnly Today
    {
        get;
        set;
    }

    private ObservableCollection<TimeSlotViewModel> _timeSlotViewModel = new ObservableCollection<TimeSlotViewModel>();
    private ObservableCollection<SlotViewModel> _slotViewModel = new ObservableCollection<SlotViewModel>();

    public IList<TimeSlotViewModel> TimeSlotViewModels
    {
        get => _timeSlotViewModel;
        set
        {
            _timeSlotViewModel.Clear();
            foreach (var viewModel in value)
            {
                _timeSlotViewModel.Add(viewModel);
            }
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TimeSlotViewModels)));
        }
    }

    public string NextEventSlot
    {
        get => NextEventSlotTextBlock.Text;
        set
        {
            NextEventSlotTextBlock.Text = value;
        }
    }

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
