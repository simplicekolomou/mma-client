using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Presentations;

public record MainPresenterServices(IMainView View, IUserAndRoomAdo<Room> AllRooms, string IdRoom, ReservationManager ReservationManager);
