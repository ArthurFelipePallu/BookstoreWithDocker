using Bookstore.Domain;
using Bookstore.Domain.Entities;
using Bookstore.Domain.Exceptions;
using Bookstore.Domain.Interfaces;
using Bookstore.Service.Services;

namespace Bookstore.Service;

public class RentBookService(BookService bookService) : IRentBookService
{
    
    public async Task<RentBookEntity> RentBook(RentBook rentBook)
    {
        var book = await bookService.GetBookById(rentBook.Book.BookId);
        if(book is null)
            throw new RentBookException("Book not found",500);
        return null;
    }
}