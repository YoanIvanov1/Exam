using Exam.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Exam.Controllers
{
    public class MatchesController : Controller
    {
        private readonly IMatchService _matchService;

        public MatchesController(IMatchService matchService)
        {
            _matchService = matchService;
        }

        // GET: Matches with search, tournament filter and pagination
        public async Task<IActionResult> Index(string? searchTerm, int? tournamentId, int page = 1)
        {
            var model = await _matchService.GetPagedAsync(searchTerm, tournamentId, page);

            return View(model);
        }
    }
}
