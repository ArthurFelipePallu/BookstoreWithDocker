namespace Bookstore.Domain.Exceptions;

public class RentBookException : Exception
{
    public int StatusCode { get; set; }

    public RentBookException(string message, int statusCode) : base(message)
    {
        StatusCode = statusCode;
    }
    
    public RentBookException(string message,Exception innerException ,int statusCode) : base(message,innerException)
    {
        StatusCode = statusCode;
    }
}