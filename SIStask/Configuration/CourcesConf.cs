using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIStask.Models;

namespace SIStask.Configuration
{
    internal class CourcesConf : IEntityTypeConfiguration<Courses>
    {
        public void Configure(EntityTypeBuilder<Courses> builder)
        {
            builder.HasKey(x => x.CourseId);
            builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Credits).IsRequired();

            builder.HasOne(c => c.Departments)
             .WithMany(d => d.Courses)
             .HasForeignKey(c => c.DepartmentId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
