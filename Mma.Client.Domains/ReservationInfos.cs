namespace Mma.Client.Domains;

public record ReservationInfos(string Room, int Capacity, string UserName, string Mamtricule, string Email, string Description, DateOnly Date, Slot Slot);
