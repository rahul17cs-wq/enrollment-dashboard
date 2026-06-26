using Microsoft.AspNetCore.Mvc;
using EnrollmentSystem.Business;
using EnrollmentSystem.Models;

namespace EnrollmentSystem.Controllers
{
    public class EnrollmentsController : Controller
    {
        private readonly IEnrollmentService _enrollmentService;

        public EnrollmentsController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        // GET: /Enrollments
        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, string? status, int pageNumber = 1)
        {
            try
            {
                var (enrollments, summary) = await _enrollmentService.GetDashboardDataAsync(
                    startDate, endDate, status, pageNumber, pageSize: 20);

                var viewModel = new EnrollmentDashboardViewModel
                {
                    Enrollments = enrollments,
                    Summary = summary,
                    StartDate = startDate,
                    EndDate = endDate,
                    Status = status,
                    PageNumber = pageNumber
                };

                return View(viewModel);
            }
            catch (ArgumentException ex)
            {
                // Input validation failed (bad date range or invalid status)
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(new EnrollmentDashboardViewModel());
            }
        }

        // GET: /Enrollments/Details/{id}
        public async Task<IActionResult> Details(int id)
        {
            var enrollment = await _enrollmentService.GetEnrollmentDetailsAsync(id);

            if (enrollment == null)
            {
                // IDOR protection: non-existent ID handled gracefully, not an exception/crash
                return NotFound();
            }

            return View(enrollment);
        }
    }
}