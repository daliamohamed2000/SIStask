using System.ComponentModel.DataAnnotations;

namespace SIStask.Models
{
    internal class Library
    {
        public int LibraryId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = null!;

        [Required]
        [MaxLength(200)]
        public string Location { get; set; } = default!;

        public ICollection<Book> Books { get; set; } = new HashSet<Book>();
    }
}
