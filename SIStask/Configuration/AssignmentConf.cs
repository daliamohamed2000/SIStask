using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIStask.Models;

namespace SIStask.Configuration
{
    internal class AssignmentConf : IEntityTypeConfiguration<Assignment>
    {
        public void Configure(EntityTypeBuilder<Assignment> builder)
        {
            builder.Property(ass => ass.Title).HasMaxLength(200).IsRequired();
            builder.HasOne(ass => ass.Course).WithMany(c => c.Assignments)
                .HasForeignKey(ass => ass.CourseId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
