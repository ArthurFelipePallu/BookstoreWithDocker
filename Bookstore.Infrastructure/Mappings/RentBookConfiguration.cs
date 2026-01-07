using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bookstore.Infrastructure.Mappings;

public class RentBookConfiguration: IEntityTypeConfiguration<RentBookEntity>
{
    public void Configure(EntityTypeBuilder<RentBookEntity> builder)
    {
        builder.ToTable("RentBook");
        
        builder.HasKey(p => p.RentBookId);
        builder.Property(p => p.RentBookId).HasColumnName("rentbook_id");
        
        builder.Property(p => p.RentDate)
            .HasColumnType("datetime")
            .IsRequired();
        
        builder.Property(p => p.RentTime)
            .HasConversion<long>() // Maps to bigint in SQL Server
            .IsRequired();
        
        
        builder.HasOne(q => q.Book)
            .WithMany()
            .HasForeignKey(q => q.BookId)
            .IsRequired();
        
        builder.HasOne(q => q.Client)
            .WithMany()
            .HasForeignKey(q => q.ClientId)
            .IsRequired();
        
        builder.HasOne(q => q.Employee)
            .WithMany()
            .HasForeignKey(q => q.EmployeeId)
            .IsRequired();
    }
    
}

// public Guid RentBookId { get; set; }
// public DateTime RentDate { get; set; }
// public Guid BookId { get; set; }
// public Guid ClientId { get; set; }
// public Guid EmployeeId { get; set; }
// public TimeSpan RentTime { get; set; }