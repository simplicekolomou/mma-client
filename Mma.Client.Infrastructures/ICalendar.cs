using Ical.Net;

namespace Mma.Client.Infrastructures;

public interface ICalendar
{
    Calendar GetCalendar();
}
