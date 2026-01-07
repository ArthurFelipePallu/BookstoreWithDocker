namespace Bookstore.Domain.Interfaces;

public interface IBookService 
{
    
    public Task<Book> GetBookById(Guid bookId);
    
}