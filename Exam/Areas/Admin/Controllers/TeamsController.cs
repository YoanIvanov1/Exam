using Exam.Services.Contracts;
using Exam.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Exam.Areas.Admin.Controllers
{
    public class TeamsController : AdminController
    {
        private readonly ITeamService _teamService;

        public TeamsController(ITeamService teamService)
        {
            _teamService = teamService;
        }

        // GET: Manage teams page
        public async Task<IActionResult> Index()
        {
            var teams = await _teamService.GetAllAsync();

            return View(teams);
        }

        // GET: Add team page
        public IActionResult Create()
        {
            return View(new TeamFormViewModel());
        }

        // POST: Add team
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TeamFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var error = await _teamService.CreateAsync(model);

            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Edit team page
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _teamService.GetEditFormAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        // POST: Edit team
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TeamFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var error = await _teamService.EditAsync(model);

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
            var model = await _teamService.GetByIdAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        // POST: Delete team
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var model = await _teamService.GetByIdAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            var error = await _teamService.DeleteAsync(id);

            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
