using Bookstore.Domain.Entities;

namespace Bookstore.Domain.Interfaces;

public interface IRentBookService
{
    public Task<RentBookEntity> RentBook(RentBook rentBook);
}