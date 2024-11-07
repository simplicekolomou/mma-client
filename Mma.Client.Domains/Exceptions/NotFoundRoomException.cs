namespace Mma.Client.Domains.Exceptions;

public class NotFoundRoomException : Exception
{
    public NotFoundRoomException(string message) : base(message)
    {
    }
}
