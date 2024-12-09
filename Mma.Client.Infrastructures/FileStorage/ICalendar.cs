using Ical.Net;

namespace Mma.Client.Infrastructures.FileStorage;

/// <summary>
/// This interface is used to abstract the Calendar type from Ical.net library.
/// </summary>
public interface ICalendar
{
    /// <summary>
    /// This method is used to get the calendar object.
    /// </summary>
    /// <returns>Returns the calendar afther initialization.</returns>
    Calendar GetCalendar();
}
