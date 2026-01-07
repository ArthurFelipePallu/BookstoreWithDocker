using Bookstore.Domain;
using Bookstore.Domain.Interfaces;

namespace Bookstore.Service.Services;

public class BookService(IBookRepository bookRepository) : IBookService
{

    

    public async Task<Book> GetBookById(Guid bookId)
    {
        return await bookRepository.GetBookById(bookId);
    }
}