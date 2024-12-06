using System.Collections.ObjectModel;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Mma.Client.Domains;
using Mma.Client.Presentations;
using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Views;

/// <summary>
/// Fenêtre principale de l'application.
/// </summary>
public partial class MainWindow : Window, IMainView, INotifyPropertyChanged
{
    private EventViewModel _eventViewModel;
    private RoomViewModel _roomViewModel;

    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="MainWindow"/>.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();

        TimeSlotForTodayDatePicker.SelectedDate = DateTime.Now;
        StartTimePicker.SelectedTime = DateTime.Now.TimeOfDay;
        EndTimePicker.SelectedTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromMinutes(30));
        ReservationDatePicker.SelectedDate = DateTime.Now;
        MyError = "";
        ReservationDescriptionTextBox.Text = "";
        TodayTextBlock.Text = DateTime.Now.ToString("dddd dd MMMM", new System.Globalization.CultureInfo("fr-FR"))+", ";
        ActualSlotTextBlock.Text = AdaptSlot(TimeOnly.FromDateTime(DateTime.Now)).ToString("HH:mm");
    }

    /// <summary>
    /// Obtient ou définit le ViewModel de l'événement.
    /// </summary>
    public EventViewModel EventViewModel
    {
        get => _eventViewModel;
        set
        {
            _eventViewModel = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(EventViewModel)));
        }
    }

    /// <summary>
    /// Obtient ou définit le message d'erreur.
    /// </summary>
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

    /// <summary>
    /// Obtient ou définit le ViewModel de la salle.
    /// </summary>
    public RoomViewModel RoomViewModel
    {
        get => _roomViewModel;
        set
        {
            _roomViewModel = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(RoomViewModel)));
        }
    }

    /// <summary>
    /// Obtient ou définit les ViewModels des créneaux horaires.
    /// </summary>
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

    /// <summary>
    /// Obtient ou définit le matricule.
    /// </summary>
    public string Matricule
    {
        get => MatriculeTextBox.Text ?? string.Empty;
        set => MatriculeTextBox.Text = value;
    }

    /// <summary>
    /// Obtient ou définit la description de la réservation.
    /// </summary>
    public string ReservationDescription
    {
        get => ReservationDescriptionTextBox.Text ?? string.Empty;
        set => ReservationDescriptionTextBox.Text = value;
    }

    /// <summary>
    /// Obtient ou définit la date.
    /// </summary>
    public DateOnly Date
    {
        get => DateOnly.FromDateTime(TimeSlotForTodayDatePicker.SelectedDate?.DateTime ?? DateTime.Now);
        set => TimeSlotForTodayDatePicker.SelectedDate = value.ToDateTime(TimeOnly.MinValue).Date;
    }

    /// <summary>
    /// Obtient ou définit la date de réservation.
    /// </summary>
    public DateOnly ReservationDate
    {
        get => DateOnly.FromDateTime(ReservationDatePicker.SelectedDate?.DateTime ?? DateTime.Now);
        set => ReservationDatePicker.SelectedDate = value.ToDateTime(TimeOnly.MinValue).Date;
    }

    /// <summary>
    /// Obtient ou définit le créneau horaire actuel.
    /// </summary>
    public Slot ActualSlot { get; set; }

    // Obtient ou définit la date d'aujourd'hui.
    public DateOnly Today { get; set; }

    /// <summary>
    /// Obtient ou définit le créneau horaire.
    /// </summary>
    public Slot Slot
    {
        get => new Slot(TimeOnly.FromTimeSpan(StartTimePicker.SelectedTime.GetValueOrDefault()), TimeOnly.FromTimeSpan(EndTimePicker.SelectedTime.GetValueOrDefault()));
        set
        {
            StartTimePicker.SelectedTime = value.Start.ToTimeSpan();
            EndTimePicker.SelectedTime = value.End.ToTimeSpan();
        }
    }

    /// <summary>
    /// Obtient ou définit le nombre de personnes.
    /// </summary>
    public int NbPerson
    {
        get => (int)(NbPersonneInput.Value ?? 1);
        set => NbPersonneInput.Value = value;
    }

    /// <summary>
    /// Obtient ou définit la description.
    /// </summary>
    public string Description { get; set; }

    //Les événements
    /// <summary>
    /// Se déclenche lors de l'ajout d'une réservation.
    /// </summary>
    public event EventHandler<EventArgs>? AddReservation;

    /// <summary>
    /// Se déclenche lors du changement de date pour les ViewModels des créneaux horaires.
    /// </summary>
    public event EventHandler<EventArgs>? DateForTimeSlotViewModelsChanged;

    //Les actions
    /// <summary>
    /// Gère le clic sur le bouton de réservation.
    /// </summary>
    private void OnReservationButton_Clicked(object? sender, RoutedEventArgs e)
    {
        AddReservation?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Gère le changement de date pour le DatePicker des créneaux horaires.
    /// </summary>
    private void OnTimeSlotForTodayDatePicker_Changed(object? sender, DatePickerSelectedValueChangedEventArgs e)
    {
        DateForTimeSlotViewModelsChanged?.Invoke(this, EventArgs.Empty);
    }

    public ISet<int> GetToggleKeys() =>
        Services.Where(service => service.IsCheck).Select(service => service.IdService).ToHashSet();
}
