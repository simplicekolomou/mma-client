using Mma.Client.Domains.Services;

namespace Mma.Client.Presentations;

public record MainPresenterServices(IMainView View, IAllRooms AllRooms, string IdRoom, ReservationManager ReservationManager);
