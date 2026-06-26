 
  

    namespace EnrollmentSystem.Models
    {
        public class Participant
        {
            public int ParticipantID { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public DateTime DateOfBirth { get; set; }
            public bool Active { get; set; }
            public DateTime CreatedDate { get; set; }
            public DateTime ModifiedDate { get; set; }

            public ICollection<Enrollment> Enrollments { get; set; }
        }
    }
 