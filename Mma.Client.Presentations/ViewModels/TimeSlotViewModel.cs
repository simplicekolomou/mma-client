using System.ComponentModel;
using Mma.Client.Domains;

namespace Mma.Client.Presentations.ViewModels;

/// <summary>
/// Représente un modèle de vue pour un créneau horaire.
/// </summary>
public class TimeSlotViewModel : INotifyPropertyChanged
{
    private string _slotStart;
    private Availability _availability;
    private DateOnly _date;

    /// <summary>
    /// Obtient ou définit l'heure de début du créneau.
    /// </summary>
    public string Slot
    {
        get => _slotStart;
        set
        {
            if (_slotStart != value)
            {
                _slotStart = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Slot)));
            }
        }
    }

    /// <summary>
    /// Obtient ou définit la disponibilité du créneau.
    /// </summary>
    public Availability Availability
    {
        get => _availability;
        set
        {
            if (_availability != value)
            {
                _availability = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Availability)));
            }
        }
    }

    /// <summary>
    /// Obtient ou définit la date du créneau.
    /// </summary>
    public DateOnly Date
    {
        get => _date;
        set
        {
            if (_date != value)
            {
                _date = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Date)));
            }
        }
    }

    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="TimeSlotViewModel"/>.
    /// </summary>
    /// <param name="slot">L'heure de début du créneau.</param>
    /// <param name="availability">La disponibilité du créneau.</param>
    public TimeSlotViewModel(string slot, Availability availability)
    {
        _slotStart = slot;
        _availability = availability;
    }

    /// <summary>
    /// Obtient la couleur associée à la disponibilité du créneau.
    /// </summary>
    public string Color => Availability switch
    {
        Availability.Available => "#08fca4",
        Availability.Occupied => "#f905a3",
        _ => "#000000"
    };

    public event PropertyChangedEventHandler? PropertyChanged;
}
