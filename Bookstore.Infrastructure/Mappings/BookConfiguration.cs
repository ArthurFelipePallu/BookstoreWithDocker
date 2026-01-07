using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bookstore.Infrastructure.Mappings;

public class BookConfiguration: IEntityTypeConfiguration<BookEntity>
{
    public void Configure(EntityTypeBuilder<BookEntity> builder)
    {
        builder.ToTable("Book");
        
        builder.HasKey(p => p.BookId);
        builder.Property(p => p.BookId).HasColumnName("book_id");
        
        builder.Property(p => p.Title)
            .HasColumnType("varchar")
            .HasMaxLength(100)
            .IsRequired();
        
        builder.Property(p => p.YearPrinted)
            .HasColumnType("varchar")
            .HasMaxLength(100);

        builder.HasMany(c => c.RentBooks)
            .WithOne(q => q.Book)
            .HasForeignKey(q => q.BookId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}