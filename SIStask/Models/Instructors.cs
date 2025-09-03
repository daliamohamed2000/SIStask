using System.ComponentModel.DataAnnotations;

namespace SIStask.Models
{
    internal class Instructors
    {
        public int InstructorId { get; set; }
        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = null!;
        [Required]
        [MaxLength(150)]
        public string Email { get; set; } = null!;
        [MaxLength(20)]
        public string? Phone { get; set; }
        public DateOnly HireDate { get; set; }

        public int DepartmentId { get; set; }
        public Departments Departments { get; set; } = null!;

        ICollection<Courses> Courses { get; set; } = new HashSet<Courses>();


    }
}
