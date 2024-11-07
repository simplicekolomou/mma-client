using Mma.Client.Domains;
using Mma.Client.Domains.Exceptions;
using Mma.Client.Domains.Services;
using Serilog;

namespace Mma.Client.Presentations;

public class MainPresenter
{
    private readonly IMainView _view;
    private readonly IEventList _eventList;
    private ReservationRequest _reservationRequest;
    private static readonly ILogger Logger = Log.ForContext<MainPresenter>();

    public MainPresenter(IMainView view, IEventList eventList, ReservationRequest reservationRequest)
    {
        view.Presenter = this;
        _eventList = eventList;
        view.Date = DateOnly.FromDateTime(DateTime.Now);
        _reservationRequest = reservationRequest;
        _view = view;

        _eventList = eventList;
        _view.EventItems = _eventList
            .Select(item => new EventViewModel(item))
            .ToList();
    }

    public void OnAddReservation()
    {
        var reservation = new Reservation(_view.IdRoom, _view.Matricule, _view.Date, _view.Slot,  _view.Description, _view.NbPersonnes);

        _reservationRequest.AddReservation(reservation);
    }

    private void processReservation(Reservation reservation)
    {
        try
        {
            if (_reservationRequest.IsValidReservation(reservation))
            {
                _reservationRequest.AddReservation(reservation);
            }else
            {
                Logger.Information("La réservation n'est pas valide");
            }
        }
        catch (NotFoundUserException e)
        {
            Logger.Information(e.Message);
        }
        catch (NotFoundRoomException e)
        {
            Logger.Information(e.Message);
        }
        catch (OutOfCapacityException e)
        {
            Logger.Information(e.Message);
        }
        catch (OccupiedException e)
        {
            Logger.Information(e.Message);
        }
    }

    public void OnAddReservation(Reservation reservation)
    {
        //_eventList.Add(reservation);
        _view.EventItems = _eventList
            .Select(item => new EventViewModel(item))
            .ToList();
    }
}
