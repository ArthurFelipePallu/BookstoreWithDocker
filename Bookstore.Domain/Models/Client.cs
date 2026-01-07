namespace Bookstore.Domain;

public class Client
{
    public Guid ClientId { get; set; }
    public string Name { get; set; }
    public DateTime? DateOfBirth { get; set; }
}