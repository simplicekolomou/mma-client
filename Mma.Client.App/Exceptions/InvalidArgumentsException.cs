using System;

namespace Mma.Client.App.Exceptions;

public class InvalidArgumentsException : Exception
{
    public InvalidArgumentsException(string message) : base(message)
    {
    }
}
