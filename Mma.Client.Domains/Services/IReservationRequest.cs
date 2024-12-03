namespace Mma.Client.Domains.Services;

public interface IReservationRequest
{
    bool IsValidReservation(Reservation reservation);
    void AddReservation(Reservation reservation);
}
