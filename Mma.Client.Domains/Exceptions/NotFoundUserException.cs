namespace Mma.Client.Domains.Exceptions;

public class NotFoundUserException : Exception
{
    public NotFoundUserException(string message) : base(message)
    {
    }
}
