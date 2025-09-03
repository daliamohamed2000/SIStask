using System.ComponentModel.DataAnnotations;

namespace SIStask.Models
{
    internal class Departments
    {
        public int DepartmentId { get; set; }
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = null!;
        [MaxLength(100)]
        public string? OfficeLocation { get; set; }

        public int? HeadOfDepartmentId { get; set; }
        public Instructors? instructor { get; set; }


        public ICollection<Students> Students { get; set; } = new HashSet<Students>();
        public ICollection<Instructors> Instructors { get; set; } = new HashSet<Instructors>();
        public ICollection<Courses> Courses { get; set; } = new HashSet<Courses>();
    }
}
