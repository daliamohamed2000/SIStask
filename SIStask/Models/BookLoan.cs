namespace SIStask.Models
{
    internal class BookLoan
    {
        public int LoanId { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public int StudentId { get; set; }
        public Students Student { get; set; } = null!;

        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
