using System;
using System.Collections.Generic;

namespace EnrollmentSystem.Models
{
    public class EnrollmentDashboardViewModel
    {
        public List<EnrollmentListItem> Enrollments { get; set; } = new List<EnrollmentListItem>();
        public EnrollmentSummary Summary { get; set; } = new EnrollmentSummary();
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Status { get; set; }
        public int PageNumber { get; set; }
    }
}