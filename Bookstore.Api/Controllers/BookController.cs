using Bookstore.Api.Response;
using Bookstore.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.Api;

public class BookController : Controller
{
    private readonly IBookService _bookService;
    
    public BookController(IBookService bookService)
    {
        _bookService = bookService;
    }
    
    // GET
    public async Task<ActionResult<BookResponse>> BuscarLivro(Guid id)
    {
        //instanciar service

        await _bookService.GetBookById(id);
        //retorna o livro
        return null;
    }
    
    
}