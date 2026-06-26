namespace EnrollmentSystem.Models
{
    public class EnrollmentSummary
    {
        public int TotalEnrollments { get; set; }
        public int ActiveEnrollments { get; set; }
        public int CompletedEnrollments { get; set; }
        public int WithdrawnEnrollments { get; set; }
    }
}