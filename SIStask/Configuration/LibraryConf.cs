using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIStask.Models;

namespace SIStask.Configuration
{
    internal class LibraryConf : IEntityTypeConfiguration<Library>
    {
        public void Configure(EntityTypeBuilder<Library> builder)
        {
            builder.HasKey(x => x.LibraryId);
            builder.Property(l => l.Name).HasMaxLength(200).IsRequired();
            builder.Property(l => l.Location).HasMaxLength(200).IsRequired();
        }
    }
}
