using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIStask.Models;

namespace SIStask.Configuration
{
    internal class BookLoanConf : IEntityTypeConfiguration<BookLoan>
    {
        public void Configure(EntityTypeBuilder<BookLoan> builder)
        {
            builder.HasKey(x => x.LoanId);
            builder.HasOne(x => x.Book).WithMany(bk => bk.BookLoans)
             .HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Student).WithMany(s => s.BookLoans)
             .HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
