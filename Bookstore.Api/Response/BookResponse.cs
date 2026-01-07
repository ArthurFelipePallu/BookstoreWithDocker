using Microsoft.AspNetCore.Mvc;

namespace Bookstore.Api.Response;

public class BookResponse 
{
    public Guid BookId { get; set; }
    public string Titulo { get; set; }
    public string? Ano { get; set; }
}