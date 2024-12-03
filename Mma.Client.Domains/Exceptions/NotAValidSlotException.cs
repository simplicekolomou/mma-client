namespace Mma.Client.Domains.Exceptions;

public class NotAValidSlotException : Exception
{
    public NotAValidSlotException(string message) : base(message)
    {
    }
}
