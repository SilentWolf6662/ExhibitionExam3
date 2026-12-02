namespace Exhibition.SharedKernelLib.Exceptions;

// Kastes af et repository når data er ændret af en anden, siden det blev hentet (optimistisk concurrency).
// Arver ikke fra DomainException, da det ikke er et brud på reglerne. API'et svarer 409 Conflict
public class ConcurrencyException : Exception
{
    public ConcurrencyException(string message) : base(message) { }
}
