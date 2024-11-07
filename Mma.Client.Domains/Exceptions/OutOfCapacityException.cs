namespace Mma.Client.Domains.Exceptions;

public class OutOfCapacityException : Exception
{
    public OutOfCapacityException(string message) : base(message)
    {
    }
}
