using Exam.Services.Contracts;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Exam.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMatchService _matchService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IMatchService matchService, ILogger<HomeController> logger)
        {
            _matchService = matchService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var matches = await _matchService.GetAllAsync();

            return View(matches);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // GET: 500 error page
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

            if (exceptionFeature != null)
            {
                _logger.LogError(exceptionFeature.Error,
                    "Unhandled exception on {Path}", exceptionFeature.Path);
            }

            Response.StatusCode = StatusCodes.Status500InternalServerError;

            return View();
        }

        // GET: 404 and other status code error pages
        public IActionResult StatusCodeError(int statusCode)
        {
            Response.StatusCode = statusCode;

            if (statusCode >= 500)
            {
                return View("Error");
            }

            return View("NotFound");
        }
    }
}
