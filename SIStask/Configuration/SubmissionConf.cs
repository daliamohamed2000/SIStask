using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIStask.Models;

namespace SIStask.Configuration
{
    internal class SubmissionConf : IEntityTypeConfiguration<Submission>
    {
        public void Configure(EntityTypeBuilder<Submission> builder)
        {
            builder.HasKey(x => x.SubmissionId);
            builder.Property(x => x.Grade).HasPrecision(5, 2);

            builder.HasOne(x => x.Assignment).WithMany(a => a.Submissions)
                .HasForeignKey(x => x.AssignmentId).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Student).WithMany(s => s.Submissions)
                .HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
