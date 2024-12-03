namespace Mma.Client.Infrastructures;

public interface ICalendarLoader
{
    ICalendar? Load(string filePath);

    void Save(string filePath, ICalendar calendar);
}
