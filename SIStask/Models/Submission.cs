namespace SIStask.Models
{
    internal class Submission
    {
        public int SubmissionId { get; set; }

        public int AssignmentId { get; set; }
        public Assignment Assignment { get; set; } = null!;
        public int StudentId { get; set; }
        public Students Student { get; set; } = null!;

        public DateTime SubmissionDate { get; set; }
        public decimal? Grade { get; set; }
    }
}
