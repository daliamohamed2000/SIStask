using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIStask.Models;

namespace SIStask.Configuration
{
    internal class ExamResultConf : IEntityTypeConfiguration<ExamResult>
    {
        public void Configure(EntityTypeBuilder<ExamResult> builder)
        {
            builder.HasKey(x => x.ExamResultId);
            builder.Property(x => x.Score).HasPrecision(5, 2);
            builder.HasIndex(x => new { x.ExamId, x.StudentId }).IsUnique();

            builder.HasOne(x => x.Exam).WithMany(ex => ex.ExamResults)
                .HasForeignKey(x => x.ExamId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
