 
 

    namespace EnrollmentSystem.Models
    {
        public class Enrollment
        {
            public int EnrollmentID { get; set; }
            public int ParticipantID { get; set; }
            public int ProgramID { get; set; }
            public DateTime EnrollmentDate { get; set; }
            public DateTime? CompletionDate { get; set; }
            public string Status { get; set; }
            public string Notes { get; set; }
            public DateTime CreatedDate { get; set; }
            public DateTime ModifiedDate { get; set; }

            public Participant Participant { get; set; }
            public Programs Program { get; set; }
        }
    }
 
