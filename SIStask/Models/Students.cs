using System.ComponentModel.DataAnnotations;

namespace SIStask.Models
{
    internal class Students
    {
        public int StudentId { get; set; }
        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = null!;
        [Required]
        [MaxLength(150)]
        public string Email { get; set; } = null!;
        [MaxLength(20)]
        public string? Phone { get; set; }
        [Required]
        public DateOnly BirthDate { get; set; }
        [MaxLength(300)]
        public string? Address { get; set; }

        public int DepartmentId { get; set; }
        public Departments department { get; set; }

        public ICollection<Enrollments> Enrollments { get; set; } = new HashSet<Enrollments>();
        public ICollection<Submission> Submissions { get; set; } = new HashSet<Submission>();
        public ICollection<BookLoan> BookLoans { get; set; } = new HashSet<BookLoan>();
    }
}
