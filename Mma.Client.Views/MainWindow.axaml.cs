using System.Collections.ObjectModel;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Mma.Client.Presentations;
using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Views;

/// <summary>
/// This class represents the main window of the application.
/// </summary>
public partial class MainWindow : Window, IMainView, INotifyPropertyChanged
{
    private EventViewModel _eventViewModel;
    private RoomViewModel _roomViewModel;


    /// <summary>
    /// Initializes a new instance of the <see cref="MainWindow"/> class.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();

        TimeSlotForTodayDatePicker.SelectedDate = DateTime.Now;
        TimeOnly time = AdaptSlot(TimeOnly.FromTimeSpan(DateTime.Now.TimeOfDay));
        StartTimePicker.SelectedTime = time.ToTimeSpan();
        EndTimePicker.SelectedTime = time.ToTimeSpan().Add(TimeSpan.FromMinutes(30));
        ReservationDatePicker.SelectedDate = DateTime.Now;
        _myError = "";
        ReservationDescriptionTextBox.Text = "";
        TodayTextBlock.Text = DateTime.Now.ToString("dddd dd MMMM", new System.Globalization.CultureInfo("fr-FR"))+", ";
        ActualSlotTextBlock.Text = AdaptSlot(TimeOnly.FromDateTime(DateTime.Now)).ToString("HH:mm");
    }


    private string _myError;
    public string MyError
    {
        get => _myError;
        set
        {
            _myError = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(MyError)));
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

    public EventViewModel EventViewModel {
        get => _eventViewModel;
        set
        {
            _eventViewModel = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(EventViewModel)));
        }
    }

    private readonly ObservableCollection<TimeSlotViewModel> _timeSlotViewModel = new ObservableCollection<TimeSlotViewModel>();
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

    private ObservableCollection<ServiceViewModel> _serViewModels = new ObservableCollection<ServiceViewModel>();
    public IList<ServiceViewModel> Services
    {
        get => _serViewModels;
        set
        {
            _serViewModels.Clear();
            foreach (var viewModel in value)
            {
                _serViewModels.Add(viewModel);
            }
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Services)));
        }
    }
    public new event PropertyChangedEventHandler? PropertyChanged;

    private TimeOnly AdaptSlot(TimeOnly time) => time.Minute < 30 ? new TimeOnly(time.Hour, 0) : new TimeOnly(time.Hour, 30);

    public string Matricule
    {
        get => MatriculeTextBox.Text ?? string.Empty;
        set => MatriculeTextBox.Text = value;
    }

    public string ReservationDescription
    {
        get => ReservationDescriptionTextBox.Text ?? string.Empty;
        set => ReservationDescriptionTextBox.Text = value;
    }

    public DateOnly Date
    {
        get => DateOnly.FromDateTime(TimeSlotForTodayDatePicker.SelectedDate?.DateTime ?? DateTime.Now);
        set => TimeSlotForTodayDatePicker.SelectedDate = value.ToDateTime(TimeOnly.MinValue).Date;
    }

    public DateOnly ReservationDate
    {
        get => DateOnly.FromDateTime(ReservationDatePicker.SelectedDate?.DateTime ?? DateTime.Now);
        set => ReservationDatePicker.SelectedDate = value.ToDateTime(TimeOnly.MinValue).Date;
    }

    public DateOnly Today { get; set; }

    /*public Slot ActualSlot { get; set; }
    public Slot Slot
    {
        get => new Slot(TimeOnly.FromTimeSpan(StartTimePicker.SelectedTime.GetValueOrDefault()), TimeOnly.FromTimeSpan(EndTimePicker.SelectedTime.GetValueOrDefault()));
        set
        {
            StartTimePicker.SelectedTime = value.Start.ToTimeSpan();
            EndTimePicker.SelectedTime = value.End.ToTimeSpan();
        }
    }*/

    public SlotViewModel ActualSlot { get; set; }

    public SlotViewModel Slot
    {
        get => new SlotViewModel(TimeOnly.FromTimeSpan(StartTimePicker.SelectedTime.GetValueOrDefault()), TimeOnly.FromTimeSpan(EndTimePicker.SelectedTime.GetValueOrDefault()));
        set
        {
            StartTimePicker.SelectedTime = value.Start.ToTimeSpan();
            EndTimePicker.SelectedTime = value.End.ToTimeSpan();
        }
    }

    public int NbPerson
    {
        get => (int)(NbPersonneInput.Value ?? 1);
        set => NbPersonneInput.Value = value;
    }

    public string Description { get; set; }

    public event EventHandler<EventArgs>? AddReservation;

    public event EventHandler<EventArgs>? DateForTimeSlotViewModelsChanged;

    /// <summary>
    /// This method is called when the user clicks on the "Réserver" button.
    /// </summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The routed event args.</param>
    private void OnReservationButton_Clicked(object? sender, RoutedEventArgs e)
    {
        AddReservation?.Invoke(this, EventArgs.Empty);
        foreach (var service in Services)
        {
            service.IsCheck = false;
        }
    }

    /// <summary>
    /// This method is called when the user changes the date in the date picker.
    /// </summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The event args.</param>
    private void OnTimeSlotForTodayDatePicker_Changed(object? sender, DatePickerSelectedValueChangedEventArgs e)
    {
        DateForTimeSlotViewModelsChanged?.Invoke(this, EventArgs.Empty);
    }

    public ISet<int> GetToggleKeys() =>
        Services
            .Where(service => service.IsCheck)
            .Select(service => service.IdService)
            .ToHashSet();
}
