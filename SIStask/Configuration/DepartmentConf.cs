using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIStask.Models;

namespace SIStask.Configuration
{
    internal class DepartmentConf : IEntityTypeConfiguration<Departments>
    {
        public void Configure(EntityTypeBuilder<Departments> builder)
        {
            builder.HasKey(x => x.DepartmentId);
            builder.Property(d => d.Name).HasMaxLength(200).IsRequired();
            builder.Property(d => d.OfficeLocation).HasMaxLength(100);
            builder.HasIndex(d => d.Name).IsUnique();

            builder.HasOne(d => d.instructor).WithMany().HasForeignKey(d => d.HeadOfDepartmentId)
             .OnDelete(DeleteBehavior.NoAction);
        }

    }
}
