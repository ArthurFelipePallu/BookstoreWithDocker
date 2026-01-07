using System.Reflection;
using Bookstore.Domain;
using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Infrastructure;

public class BookStoreDbContext : DbContext
{

    public BookStoreDbContext(DbContextOptions<BookStoreDbContext> options) : base(options)
    {
        
    }
    
    public DbSet<BookEntity> Book { get; set; }
    public DbSet<ClientEntity> Client { get; set; }
    public DbSet<EmployeeEntity> Employee { get; set; }
    public DbSet<RentBookEntity> RentBook { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}