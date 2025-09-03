using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIStask.Models;

namespace SIStask.Configuration
{
    internal class StudentConf : IEntityTypeConfiguration<Students>
    {
        public void Configure(EntityTypeBuilder<Students> Ebuilder)
        {
            Ebuilder.HasKey(x => x.StudentId);
            Ebuilder.HasIndex(x => x.Email).IsUnique();
            Ebuilder.Property(x => x.Email).HasMaxLength(150).IsRequired();
            Ebuilder.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            Ebuilder.Property(x => x.Phone).HasMaxLength(20);
            Ebuilder.Property(x => x.Address).HasMaxLength(300);

            Ebuilder.HasOne(e => e.department).WithMany(d => d.Students)
                .HasForeignKey(e => e.DepartmentId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
