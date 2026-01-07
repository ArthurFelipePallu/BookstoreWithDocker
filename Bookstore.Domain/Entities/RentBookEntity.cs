namespace Bookstore.Domain.Entities;

public class RentBookEntity
{
    public Guid RentBookId { get; set; }
    public DateTime RentDate { get; set; }
    public Guid BookId { get; set; }
    public Guid ClientId { get; set; }
    public Guid EmployeeId { get; set; }
    public TimeSpan RentTime { get; set; }
    
    public BookEntity Book { get; set; }
    public ClientEntity Client { get; set; }
    public EmployeeEntity Employee { get; set; }
}