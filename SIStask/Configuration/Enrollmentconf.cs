using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIStask.Models;

namespace SIStask.Configuration
{
    internal class Enrollmentconf : IEntityTypeConfiguration<Enrollments>
    {
        public void Configure(EntityTypeBuilder<Enrollments> builder)
        {
            builder.HasKey(x => x.EnrollmentId);
            builder.HasIndex(e => new { e.StudentId, e.CourseId }).IsUnique();
            builder.Property(e => e.Grade).HasPrecision(5, 2);

            builder.HasOne(e => e.Student).WithMany(e => e.Enrollments)
                .HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(e => e.Courses).WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
