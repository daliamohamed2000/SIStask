using System.ComponentModel.DataAnnotations;

namespace SIStask.Models
{
    internal class Enrollments
    {
        public int EnrollmentId { get; set; }
        [Range(0, 10000)]
        public decimal? Grade { get; set; }

        public int StudentId { get; set; }
        public Students Student { get; set; }
        public int CourseId { get; set; }
        public Courses Courses { get; set; }

    }
}
