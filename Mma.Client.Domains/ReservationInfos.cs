using Mma.Client.Domains.entities;

namespace Mma.Client.Domains;

public record ReservationInfos(string IdRoom, User User, string Description, DateOnly Date, Slot Slot);
