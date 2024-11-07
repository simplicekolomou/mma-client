namespace Mma.Client.Domains.Services;

public interface IMyCalendar
{
    IDictionary<Slot, bool> BuildCalendar(string idRoom, DateOnly date);
    (ReservationInfos?, string?) VerifyAvailability(string idRoom, DateOnly date);
    bool IsRoomAvailable(string idRoom, Slot slot, DateOnly date);
}
