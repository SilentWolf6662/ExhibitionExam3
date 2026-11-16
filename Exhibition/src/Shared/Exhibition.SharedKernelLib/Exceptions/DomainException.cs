namespace Shared.Exhibition.SharedKernelLib.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
