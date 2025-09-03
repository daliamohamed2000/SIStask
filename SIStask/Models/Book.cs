using System.ComponentModel.DataAnnotations;

namespace SIStask.Models
{
    internal class Book
    {
        public int BookId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = default!;

        [Required]
        [MaxLength(200)]
        public string Author { get; set; } = null!;

        [Required]
        [MaxLength(20)]
        public string ISBN { get; set; } = null!;

        public int LibraryId { get; set; }
        public Library Library { get; set; } = null!;

        public ICollection<BookLoan> BookLoans { get; set; } = new HashSet<BookLoan>();
    }
}
