namespace Bookstore.Domain.Interfaces;

public interface IBookRepository
{
    public Task<Book> GetBookById(Guid bookId);
}