using Bookstore.Domain;
using Bookstore.Domain.Interfaces;

namespace Bookstore.Infrastructure;

public class BookRepository : IBookRepository
{
    public Task<Book> GetBookById(Guid bookId)
    {
        return  Task.FromResult(new Book { BookId = bookId, Title = "Sherlock" , YearPrinted = "1500"});
    }
}