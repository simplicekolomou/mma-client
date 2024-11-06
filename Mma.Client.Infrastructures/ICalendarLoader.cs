using Ical.Net;

namespace Mma.Client.Infrastructures;

public interface ICalendarLoader
{
    Calendar Load(string filePath);
    void Save(string filePath, Calendar calendar);
}
