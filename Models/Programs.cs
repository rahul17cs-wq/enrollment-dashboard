 
 
  
    namespace EnrollmentSystem.Models
    {
        public class Programs
        {
            public int ProgramID { get; set; }
            public string ProgramName { get; set; }
            public string Description { get; set; }
            public bool Active { get; set; }
            public DateTime CreatedDate { get; set; }
            public DateTime ModifiedDate { get; set; }

            public ICollection<Enrollment> Enrollments { get; set; }
        }
    }
 