namespace SIStask.Models
{
    public enum ExamType { Midterm, Final }
    internal class Exam
    {
        public int ExamId { get; set; }

        public int CourseId { get; set; }
        public Courses Course { get; set; } = null!;
        public DateTime ExamDate { get; set; }
        public ExamType Type { get; set; }
        public ICollection<ExamResult> ExamResults { get; set; } = new HashSet<ExamResult>();

    }
}
