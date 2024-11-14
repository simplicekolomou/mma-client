namespace Mma.Client.Presentations;

public class RoomNotFoundException : Exception
{
    public RoomNotFoundException(string message) : base(message)
    {
    }
}
