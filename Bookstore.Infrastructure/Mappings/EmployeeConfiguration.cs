using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bookstore.Infrastructure.Mappings;

public class EmployeeConfiguration: IEntityTypeConfiguration<EmployeeEntity>
{
    public void Configure(EntityTypeBuilder<EmployeeEntity> builder)
    {
        builder.ToTable("Employee");
        
        builder.HasKey(p => p.EmployeeId);
        builder.Property(p => p.EmployeeId).HasColumnName("employee_id");
        
        builder.Property(p => p.Name)
            .HasColumnType("varchar")
            .HasMaxLength(100)
            .IsRequired();
        
        builder.Property(p => p.DateOfBirth)
            .HasColumnType("datetime");

        
        
        builder.HasMany(c => c.RentBooks)
            .WithOne(q => q.Employee)
            .HasForeignKey(q => q.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
    
}