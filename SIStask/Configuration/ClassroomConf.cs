using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIStask.Models;

namespace SIStask.Configuration
{
    internal class ClassroomConf : IEntityTypeConfiguration<Classroom>
    {
        public void Configure(EntityTypeBuilder<Classroom> builder)
        {
            builder.Property(x => x.Building).HasMaxLength(100).IsRequired();
            builder.Property(x => x.RoomNumber).HasMaxLength(50).IsRequired();
        }
    }
}
