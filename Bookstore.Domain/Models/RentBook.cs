namespace Bookstore.Domain;

public class RentBook
{
    public Guid RentBookId { get; set; }
    public DateTime RentDate { get; set; }
    public Book Book { get; set; }
    public Client Client { get; set; }
    public Employee Employee { get; set; }
    public TimeSpan RentTime { get; set; }
}