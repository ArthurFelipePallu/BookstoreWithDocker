using Bookstore.Domain.Enums;

namespace Bookstore.Domain;

public class Book
{
    public Guid BookId { get; set; }
    public string Title { get; set; }
    public string? YearPrinted { get; set; }
    
    public BookStatus Status { get; set; }
}
