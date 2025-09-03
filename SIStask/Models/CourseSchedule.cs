using System.ComponentModel.DataAnnotations;

namespace SIStask.Models
{
    internal class CourseSchedule
    {
        public int ScheduleId { get; set; }
        [Required]
        [MaxLength(20)]
        public string DayOfWeek { get; set; } = null!;
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public int CourseId { get; set; }
        public Courses Course { get; set; } = null!;
        public int InstructorId { get; set; }
        public Instructors Instructor { get; set; } = null!;
        public int ClassroomId { get; set; }
        public Classroom Classroom { get; set; } = null!;
    }
}
