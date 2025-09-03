using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIStask.Models;

namespace SIStask.Configuration
{
    internal class CourseScheduleConf : IEntityTypeConfiguration<CourseSchedule>
    {
        public void Configure(EntityTypeBuilder<CourseSchedule> builder)
        {
            builder.HasKey(x => x.ScheduleId);
            builder.Property(cs => cs.DayOfWeek).HasMaxLength(20).IsRequired();

            builder.HasOne(cs => cs.Course).WithMany(c => c.CourseSchedules)
                .HasForeignKey(cs => cs.CourseId).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(cs => cs.Classroom).WithMany(r => r.CourseSchedules)
                .HasForeignKey(cs => cs.ClassroomId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
