using Ical.Net;

namespace Mma.Client.Infrastructures.FileStorage;

public class AbstractCalendar : ICalendar
{
    private readonly Calendar _calendar;

    public AbstractCalendar(Calendar calendar)
    {
        _calendar = calendar;
    }

    public Calendar GetCalendar()
    {
        return _calendar;
    }
}
