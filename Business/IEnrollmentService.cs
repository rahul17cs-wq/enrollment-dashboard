using EnrollmentSystem.Models;

namespace EnrollmentSystem.Business
{
    public interface IEnrollmentService
    {
        Task<(List<EnrollmentListItem> Enrollments, EnrollmentSummary Summary)> GetDashboardDataAsync(
            DateTime? startDate, DateTime? endDate, string? status, int pageNumber, int pageSize);

        Task<Enrollment> GetEnrollmentDetailsAsync(int id);
    }
}