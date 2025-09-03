using System.ComponentModel.DataAnnotations;

namespace SIStask.Models
{
    internal class Courses
    {
        public int CourseId { get; set; }
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = null!;
        [Required]
        [Range(0, int.MaxValue)]
        public int Credits { get; set; }

        public int DepartmentId { get; set; }
        public Departments Departments { get; set; } = null!;

        public ICollection<Enrollments> Enrollments { get; set; } = new HashSet<Enrollments>();
        public ICollection<Assignment> Assignments { get; set; } = new HashSet<Assignment>();
        public ICollection<Exam> Exams { get; set; } = new HashSet<Exam>();
        public ICollection<CourseSchedule> CourseSchedules { get; set; } = new HashSet<CourseSchedule>();
    }
}
