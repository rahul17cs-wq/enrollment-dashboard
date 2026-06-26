using Xunit;
using Moq;
using EnrollmentSystem.Business;
using EnrollmentSystem.DataAccess;
using EnrollmentSystem.Models;

namespace Tests
{
    public class EnrollmentServiceTests
    {
        private readonly Mock<IEnrollmentRepository> _mockRepo;
        private readonly EnrollmentService _service;

        public EnrollmentServiceTests()
        {
            _mockRepo = new Mock<IEnrollmentRepository>();
            _service = new EnrollmentService(_mockRepo.Object);
        }

        [Fact]
        public async Task GetDashboardDataAsync_ThrowsException_WhenStartDateAfterEndDate()
        {
            var startDate = new DateTime(2026, 6, 1);
            var endDate = new DateTime(2026, 1, 1);

            await Assert.ThrowsAsync<ArgumentException>(() =>
                _service.GetDashboardDataAsync(startDate, endDate, null, 1, 20));
        }

        [Fact]
        public async Task GetDashboardDataAsync_ThrowsException_WhenStatusIsInvalid()
        {
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _service.GetDashboardDataAsync(null, null, "DeletedRecords", 1, 20));
        }

        [Theory]
        [InlineData("Active")]
        [InlineData("Completed")]
        [InlineData("Withdrawn")]
        public async Task GetDashboardDataAsync_AllowsValidStatuses(string status)
        {
            _mockRepo.Setup(r => r.GetEnrollmentsAsync(null, null, status, 1, 20))
                .ReturnsAsync(new List<EnrollmentListItem>());
            _mockRepo.Setup(r => r.GetEnrollmentSummaryAsync(null, null))
                .ReturnsAsync(new EnrollmentSummary());

            var result = await _service.GetDashboardDataAsync(null, null, status, 1, 20);

            Assert.NotNull(result.Enrollments);
        }

        [Fact]
        public async Task GetEnrollmentDetailsAsync_ReturnsNull_WhenIdIsZeroOrNegative()
        {
            var result = await _service.GetEnrollmentDetailsAsync(0);
            Assert.Null(result);
        }
    }
}