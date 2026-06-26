using EnrollmentSystem.Models;

namespace EnrollmentSystem.DataAccess
{
    public interface IEnrollmentRepository
    {
        Task<List<EnrollmentListItem>> GetEnrollmentsAsync(DateTime? startDate, DateTime? endDate, 
            string status, int pageNumber, int pageSize);
        Task<EnrollmentSummary> GetEnrollmentSummaryAsync(DateTime? startDate, DateTime? endDate);
        Task<Enrollment> GetEnrollmentByIdAsync(int id);
    }
}