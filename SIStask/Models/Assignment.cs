using System.ComponentModel.DataAnnotations;

namespace SIStask.Models
{
    internal class Assignment
    {
        public int AssignmentId { get; set; }
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }

        public int CourseId { get; set; }
        public Courses Course { get; set; } = null!;
        public ICollection<Submission> Submissions { get; set; } = new HashSet<Submission>();

    }
}
