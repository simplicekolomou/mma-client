using Mma.Client.Domains.entities;

namespace Mma.Client.Presentations.ViewModels;

public class ActualRoomOccupationViewModel
{
    // Informations de la salle
    public string RoomId { get; }

    public string RoomName { get; }

    // Informations sur l'événement actuel
    public string CurrentEventDescription { get; }

    public string CurrentEventSlot { get; }
    public DateOnly Date { get; }

    // Informations sur l'événement suivant
    public string NextEventSlot { get; }

    public ActualRoomOccupationViewModel(Room room, Event? currentEvent, string? nextEventSlot, DateOnly date)
    {
        RoomId = room.IdRoom;
        RoomName = room.Name;

        // Renseigner les informations de l'événement actuel
        CurrentEventDescription = currentEvent?.Description ?? "Libre";
        CurrentEventSlot = currentEvent?.Slot.ToString();
        Date = date;

        // Renseigner le créneau de l'événement suivant
        NextEventSlot = nextEventSlot ?? "Libre pour le reste de la journée";
    }
}
