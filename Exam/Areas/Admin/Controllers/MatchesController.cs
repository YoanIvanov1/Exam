using Exam.Services.Contracts;
using Exam.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Exam.Areas.Admin.Controllers
{
    public class MatchesController : AdminController
    {
        private readonly IMatchService _matchService;

        public MatchesController(IMatchService matchService)
        {
            _matchService = matchService;
        }

        // GET: Manage matches page
        public async Task<IActionResult> Index()
        {
            var matches = await _matchService.GetAllAsync();

            return View(matches);
        }

        // GET: Add match page
        public async Task<IActionResult> Create()
        {
            var model = new MatchFormViewModel();
            await _matchService.LoadOptionsAsync(model);

            return View(model);
        }

        // POST: Add match
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MatchFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await _matchService.LoadOptionsAsync(model);
                return View(model);
            }

            var error = await _matchService.CreateAsync(model);

            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);
                await _matchService.LoadOptionsAsync(model);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Edit match page
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _matchService.GetEditFormAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        // POST: Edit match
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MatchFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await _matchService.LoadOptionsAsync(model);
                return View(model);
            }

            var error = await _matchService.EditAsync(model);

            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);
                await _matchService.LoadOptionsAsync(model);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Set match result page
        public async Task<IActionResult> Result(int id)
        {
            var model = await _matchService.GetResultFormAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        // POST: Set match result and pay out winning bets
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Result(MatchResultViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var error = await _matchService.SetResultAsync(model);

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
            var model = await _matchService.GetByIdAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        // POST: Delete match
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleted = await _matchService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
