using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bookstore.Infrastructure.Mappings;

public class ClientConfiguration: IEntityTypeConfiguration<ClientEntity>
{
    public void Configure(EntityTypeBuilder<ClientEntity> builder)
    {
        builder.ToTable("Client");
        
        builder.HasKey(p => p.ClientId);
        builder.Property(p => p.ClientId).HasColumnName("client_id");
        
        builder.Property(p => p.Name)
            .HasColumnType("varchar")
            .HasMaxLength(100)
            .IsRequired();
        
        builder.Property(p => p.DateOfBirth)
            .HasColumnType("datetime");

        
        builder.HasMany(c => c.RentBooks)
            .WithOne(q => q.Client)
            .HasForeignKey(q => q.ClientId)
            .OnDelete(DeleteBehavior.Restrict);
        
    }
}
