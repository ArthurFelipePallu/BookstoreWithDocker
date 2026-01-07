namespace Bookstore.Domain;

public class Employee
{
    public Guid EmployeeId { get; set; }
    public string Name { get; set; }
    public DateTime? DateOfBirth { get; set; }
}