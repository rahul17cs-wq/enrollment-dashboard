using Microsoft.EntityFrameworkCore;
using EnrollmentSystem.Models;

namespace EnrollmentSystem.DataAccess
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<EnrollmentListItem>> GetEnrollmentsAsync(
            DateTime? startDate, DateTime? endDate, string status, int pageNumber, int pageSize)
        {
            var result = await _context.EnrollmentListItems
                .FromSqlInterpolated($@"EXEC sp_GetEnrollments
                    @StartDate = {startDate},
                    @EndDate = {endDate},
                    @Status = {status},
                    @PageNumber = {pageNumber},
                    @PageSize = {pageSize}")
                .ToListAsync();

            return result;
        }

        public async Task<EnrollmentSummary> GetEnrollmentSummaryAsync(DateTime? startDate, DateTime? endDate)
        {
            var result = await _context.EnrollmentSummaries
                .FromSqlInterpolated($@"EXEC sp_GetEnrollmentSummary
                    @StartDate = {startDate},
                    @EndDate = {endDate}")
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public async Task<Enrollment> GetEnrollmentByIdAsync(int id)
        {
            return await _context.Enrollments
                .Include(e => e.Participant)
                .Include(e => e.Program)
                .FirstOrDefaultAsync(e => e.EnrollmentID == id);
        }
    }
}