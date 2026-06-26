 

namespace EnrollmentSystem.Models
{
    public class EnrollmentListItem
    {
        public int EnrollmentID { get; set; }
        public int ParticipantID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int ProgramID { get; set; }
        public string ProgramName { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public DateTime? CompletionDate { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
        public int TotalRecords { get; set; }
    }
}