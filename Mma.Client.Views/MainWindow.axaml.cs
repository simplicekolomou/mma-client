using System.Collections.ObjectModel;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Mma.Client.Domains;
using Mma.Client.Presentations;
using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Views;

#pragma warning disable HE0003 // Too Many Fields
public partial class MainWindow : Window, IMainView, INotifyPropertyChanged
{
    //private readonly ILogger? Logger = Log.ForContext<MainWindow>();
    private EventViewModel _eventViewModel;
    private RoomViewModel _roomViewModel;

    public EventViewModel EventViewModel
    {
        get => _eventViewModel;
        set
        {
            _eventViewModel = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(EventViewModel)));
        }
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

    private ObservableCollection<TimeSlotViewModel> _timeSlotViewModel = new ObservableCollection<TimeSlotViewModel>();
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


    public MainWindow()
    {
        InitializeComponent();

        TimeSlotForTodayDatePicker.SelectedDate = DateTime.Now;
        StartTimePicker.SelectedTime = DateTime.Now.TimeOfDay;
        EndTimePicker.SelectedTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromMinutes(30));
        ReservationDatePicker.SelectedDate = DateTime.Now;
        MyError = "";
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

    public string? IdRoom
    {
        get => RoomIdLabel?.Text;
        set => RoomIdLabel.Text = value;
    }

    public string? NameRoom
    {
        get => RoomNameLabel.Text;
        set => RoomNameLabel.Text = value;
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

    public string? NextEventSlot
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

    public int NbPerson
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
    //public event EventHandler<EventArgs>? LoadCalendar;
    //public event EventHandler<EventArgs>? LoadActualEvent;
    public event EventHandler<EventArgs>? AddReservation;
    public new event PropertyChangedEventHandler? PropertyChanged;

    //Les actions
    private void OnReservationButton_Clicked(object? sender, RoutedEventArgs e)
    {
        AddReservation?.Invoke(this, EventArgs.Empty);
    }
    public event EventHandler<EventArgs>? DateForTimeSlotViewModelsChanged;
    private void OnTimeSlotForTodayDatePicker_Changed(object? sender, DatePickerSelectedValueChangedEventArgs e)
    {
        DateForTimeSlotViewModelsChanged?.Invoke(this, EventArgs.Empty);
    }
}
