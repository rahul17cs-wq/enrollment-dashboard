using EnrollmentSystem.DataAccess;
using EnrollmentSystem.Models;

namespace EnrollmentSystem.Business
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _repository;
        private static readonly string[] ValidStatuses = { "Active", "Completed", "Withdrawn" };

        public EnrollmentService(IEnrollmentRepository repository)
        {
            _repository = repository;
        }

        public async Task<(List<EnrollmentListItem> Enrollments, EnrollmentSummary Summary)> GetDashboardDataAsync(
            DateTime? startDate, DateTime? endDate, string? status, int pageNumber, int pageSize)
        {
            // Validate date range: start must not be after end
            if (startDate.HasValue && endDate.HasValue && startDate > endDate)
            {
                throw new ArgumentException("Start date cannot be after end date.");
            }

            // Validate status against allowed list (whitelist)
            if (!string.IsNullOrEmpty(status) && !ValidStatuses.Contains(status))
            {
                throw new ArgumentException($"Invalid status. Must be one of: {string.Join(", ", ValidStatuses)}");
            }

            // Validate pagination values
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 50;

            var enrollments = await _repository.GetEnrollmentsAsync(startDate, endDate, status, pageNumber, pageSize);
            var summary = await _repository.GetEnrollmentSummaryAsync(startDate, endDate);

            return (enrollments, summary);
        }

        public async Task<Enrollment> GetEnrollmentDetailsAsync(int id)
        {
            if (id <= 0)
            {
                return null; // Handled gracefully in controller (IDOR protection)
            }

            return await _repository.GetEnrollmentByIdAsync(id);
        }
    }
}