using Exam.ViewModels;

namespace Exam.Services.Contracts
{
    public interface IMatchService
    {
        Task<IEnumerable<MatchViewModel>> GetAllAsync();

        Task<MatchViewModel?> GetByIdAsync(int id);

        Task<MatchFormViewModel?> GetEditFormAsync(int id);

        // Fills the team and tournament dropdowns of the form.
        Task LoadOptionsAsync(MatchFormViewModel model);

        // Returns an error message, or null when the match was saved.
        Task<string?> CreateAsync(MatchFormViewModel model);

        // Returns an error message, or null when the match was updated.
        Task<string?> EditAsync(MatchFormViewModel model);

        // Refunds all bets on the match before deleting it.
        Task<bool> DeleteAsync(int id);
    }
}
