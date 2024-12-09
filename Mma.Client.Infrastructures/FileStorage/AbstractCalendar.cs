using Ical.Net;

namespace Mma.Client.Infrastructures.FileStorage;

/// <summary>
/// This class is used to abstract the Calendar type from Ical.net library.
/// </summary>
public class AbstractCalendar : ICalendar
{
    private readonly Calendar _calendar;

    /// <summary>
    /// Initializes a new instance of the <see cref="AbstractCalendar"/> class.
    /// </summary>
    /// Constructor.
    /// <param name="calendar">The ical.net calendar object.</param>
    public AbstractCalendar(Calendar calendar)
    {
        _calendar = calendar;
    }

    public Calendar GetCalendar()
    {
        return _calendar;
    }
}
