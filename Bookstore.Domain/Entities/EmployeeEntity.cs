namespace Bookstore.Domain.Entities;

public class EmployeeEntity
{
    public Guid EmployeeId { get; set; }
    public string Name { get; set; }
    public DateTime? DateOfBirth { get; set; }
    
    public ICollection<RentBookEntity> RentBooks { get; set; }
    
}