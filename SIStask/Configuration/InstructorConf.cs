using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIStask.Models;

namespace SIStask.Configuration
{
    internal class InstructorConf : IEntityTypeConfiguration<Instructors>
    {
        public void Configure(EntityTypeBuilder<Instructors> builder)
        {
            builder.HasKey(x => x.InstructorId);
            builder.HasIndex(i => i.Email).IsUnique();
            builder.Property(i => i.Email).HasMaxLength(150).IsRequired();
            builder.Property(i => i.FullName).HasMaxLength(200).IsRequired();
            builder.Property(i => i.Phone).HasMaxLength(20);
            builder.Property(i => i.HireDate).HasColumnType("date");

            builder.HasOne(i => i.Departments)
             .WithMany(d => d.Instructors)
             .HasForeignKey(i => i.DepartmentId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
