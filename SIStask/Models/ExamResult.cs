namespace SIStask.Models
{
    internal class ExamResult
    {
        public int ExamResultId { get; set; }

        public int ExamId { get; set; }
        public Exam Exam { get; set; } = null!;
        public int StudentId { get; set; }
        public Students Student { get; set; } = null!;
        public decimal Score { get; set; }
    }
}
