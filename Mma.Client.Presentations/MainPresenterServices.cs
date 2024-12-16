using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;

namespace Mma.Client.Presentations;

/// <summary>
/// This record is used to pass the necessary services to the MainPresenter.
/// </summary>
/// <param name="View">The main view.</param>
/// <param name="Rooms">The rooms.</param>
/// <param name="IdRoom">The id of room.</param>
/// <param name="ReservationManager">The reservation manager.</param>
public record MainPresenterServices(IMainView View, IUserAndRoomAdo<Room> Rooms, string IdRoom, IReservationManager ReservationManager);
