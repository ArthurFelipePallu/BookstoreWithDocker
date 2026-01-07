namespace Bookstore.Domain.Exceptions;

public class DomainException : Exception
{
    protected DomainException(string msg):base(msg) { }
    
    protected DomainException(string msg, Exception innerException) : base(msg, innerException) { }
}