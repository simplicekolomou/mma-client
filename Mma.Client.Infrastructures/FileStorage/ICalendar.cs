using Ical.Net;

namespace Mma.Client.Infrastructures.FileStorage;

public interface ICalendar
{
    Calendar GetCalendar();
}
