using System.ComponentModel.DataAnnotations;

namespace SIStask.Models
{
    internal class Classroom
    {
        public int ClassroomId { get; set; }
        [Required]
        [MaxLength(100)]
        public string Building { get; set; } = null!;
        [Required]
        [MaxLength(50)]
        public string RoomNumber { get; set; } = null!;
        public int Capacity { get; set; }
        public ICollection<CourseSchedule> CourseSchedules { get; set; } = new HashSet<CourseSchedule>();
    }
}
