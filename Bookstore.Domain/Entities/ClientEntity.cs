namespace Bookstore.Domain.Entities;

public class ClientEntity
{
    public Guid ClientId { get; set; }
    public string Name { get; set; }
    public DateTime? DateOfBirth { get; set; }
    
    public ICollection<RentBookEntity> RentBooks { get; set; }
}