namespace Mma.Client.Domains.Services;

public interface IReservationRequest
{
    bool IsValidReservation(Reservation reservation);
    bool IsCapacitySufficient(string idRoom, int nbPersonnes);
    void AddReservation(Reservation reservation);
}
