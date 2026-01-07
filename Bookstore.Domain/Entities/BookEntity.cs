using Bookstore.Domain.Enums;

namespace Bookstore.Domain.Entities;

public class BookEntity
{
    public Guid BookId { get; set; }
    public string Title { get; set; }
    public string? YearPrinted { get; set; }
    
    public ICollection<RentBookEntity> RentBooks { get; set; }
}