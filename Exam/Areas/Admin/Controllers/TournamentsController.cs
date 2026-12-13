using Exam.Services.Contracts;
using Exam.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Exam.Areas.Admin.Controllers
{
    public class TournamentsController : AdminController
    {
        private readonly ITournamentService _tournamentService;

        public TournamentsController(ITournamentService tournamentService)
        {
            _tournamentService = tournamentService;
        }

        // GET: Manage tournaments page
        public async Task<IActionResult> Index()
        {
            var tournaments = await _tournamentService.GetAllAsync();

            return View(tournaments);
        }

        // GET: Add tournament page
        public IActionResult Create()
        {
            return View(new TournamentFormViewModel());
        }

        // POST: Add tournament
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TournamentFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var error = await _tournamentService.CreateAsync(model);

            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Edit tournament page
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _tournamentService.GetEditFormAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        // POST: Edit tournament
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TournamentFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var error = await _tournamentService.EditAsync(model);

            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Delete confirmation page
        public async Task<IActionResult> Delete(int id)
        {
            var model = await _tournamentService.GetByIdAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        // POST: Delete tournament
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var model = await _tournamentService.GetByIdAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            var error = await _tournamentService.DeleteAsync(id);

            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
