using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIStask.Models;

namespace SIStask.Configuration
{
    internal class BookConf : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Author).HasMaxLength(200).IsRequired();
            builder.Property(x => x.ISBN).HasMaxLength(20).IsRequired();
            builder.HasIndex(x => x.ISBN).IsUnique();

            builder.HasOne(x => x.Library).WithMany(l => l.Books)
                .HasForeignKey(x => x.LibraryId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
