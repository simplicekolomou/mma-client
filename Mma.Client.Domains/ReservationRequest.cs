using Mma.Client.Domains.entities;
using Mma.Client.Domains.Exceptions;
using Mma.Client.Domains.Services;

namespace Mma.Client.Domains;

public class ReservationRequest : IReservationRequest
{
    private readonly IAllUsers _allUsers;
    private readonly IAllRooms _allRooms;
    private readonly IMyCalendar _calendar;
    private readonly ICalendarRepository _calendarRepository;
    private readonly IEventDto _mapper;

    public ReservationRequest(ICalendarRepository repository, IAllUsers allUsers, IAllRooms allRooms, IMyCalendar calendar, IEventDto mapper)
    {
        _calendarRepository = repository;
        _allUsers = allUsers;
        _allRooms = allRooms;
        _calendar = calendar;
        _mapper = mapper;
    }

    public bool IsValidReservation(Reservation reservation)
    {
        Console.WriteLine("ReservationRequest.IsValidReservation");

        if (!IsExistingUser(reservation))
        {
            Console.WriteLine("Matricule inconnu");
            throw new NotFoundUserException("Matricule inconnu");
        }

        if (!IsExistingRoom(reservation))
        {
            Console.WriteLine("Salle inconnue");
            throw new NotFoundRoomException("Salle inconnue");
        }

        if (!IsCapacitySufficient(reservation.IdRoom, reservation.NbParticipants))
        {
            Console.WriteLine("Capacité insuffisante");
            throw new OutOfCapacityException("Capacité insuffisante");
        }

        if (!IsRoomAvailable(reservation))
        {
            Console.WriteLine("Salle occupée");
            throw new OccupiedException("Salle occupée");
        }
        Console.WriteLine("Reservation validée");
        return true;
    }

    private bool IsRoomAvailable(Reservation reservation)
    {
        var calendarMap = _calendar.BuildCalendar(reservation.IdRoom, reservation.Date);
        foreach (var myEvent in calendarMap)
        {
            if (myEvent.Key .Equals(reservation.Slot))
            {
                return false;
            }
        }

        return true;
    }

    private bool CheckRoomAvailabilityForReservation(IDictionary<Slot, bool> slots, Slot reservationSlot)
    {
        var reservationStartTime = reservationSlot.Start;
        var reservationEndTime = reservationSlot.End;

        foreach (var slot in slots)
        {
            if (IsSlotOverlapping(slot.Key, reservationStartTime, reservationEndTime))
            {
                if (!slot.Value && !IsConsecutiveSlot(slot.Key, reservationStartTime))
                {
                    return false;
                }
            }
        }

        return true;
    }

    private bool IsSlotOverlapping(Slot slot, TimeOnly start, TimeOnly end)
    {
        return !(slot.End < start || slot.Start > end);
    }

    private bool IsConsecutiveSlot(Slot slot, TimeOnly reservationStartTime)
    {
        return slot.End.Equals(reservationStartTime);
    }

    private bool IsExistingUser(Reservation reservation)
    {
        foreach (User user in _allUsers.GetUsers())
        {
            if (user.Matricule.Equals(reservation.Matricule))
            {
                return true;
            }
        }

        return false;
    }

    private bool IsExistingRoom(Reservation reservation)
    {
        foreach (Room room in _allRooms.GetRooms())
        {
            if (room.IdRoom.Equals(reservation.IdRoom))
            {
                return true;
            }
        }

        throw new NotFoundRoomException("Salle inconnu");
    }

    public bool IsCapacitySufficient(string idRoom, int nbPersonnes)
    {
        Room room = _allRooms.GetRoomById(idRoom);
        if (room.Capacity >= nbPersonnes)
        {
            return true;
        }

        throw new OutOfCapacityException("Capacité insuffisante");
    }

    public void AddReservation(Reservation reservation)
    {
        //User user = _allUsers.GetUserByMatricule(reservation.Matricule);
        Event eventToAdd = _mapper.ReservationToEvent(reservation);

        _calendarRepository.AddEvent(eventToAdd);
    }
}
