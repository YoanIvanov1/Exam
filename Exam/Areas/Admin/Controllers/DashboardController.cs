using Exam.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Exam.Areas.Admin.Controllers
{
    public class DashboardController : AdminController
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        // GET: Admin dashboard
        public async Task<IActionResult> Index()
        {
            var model = await _dashboardService.GetStatisticsAsync();

            return View(model);
        }
    }
}
