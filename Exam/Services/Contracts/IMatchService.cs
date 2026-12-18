using Exam.ViewModels;

namespace Exam.Services.Contracts
{
    public interface IMatchService
    {
        Task<IEnumerable<MatchViewModel>> GetAllAsync();

        // Returns one page of matches that contain the search term in a team, tournament or location.
        Task<MatchListViewModel> GetPagedAsync(string? searchTerm, int? tournamentId, int page);

        Task<MatchViewModel?> GetByIdAsync(int id);

        Task<MatchFormViewModel?> GetEditFormAsync(int id);

        // Fills the team and tournament dropdowns of the form.
        Task LoadOptionsAsync(MatchFormViewModel model);

        // Returns an error message, or null when the match was saved.
        Task<string?> CreateAsync(MatchFormViewModel model);

        // Returns an error message, or null when the match was updated.
        Task<string?> EditAsync(MatchFormViewModel model);

        // Refunds all bets on the match before deleting it. Matches with a result can't be deleted.
        Task<bool> DeleteAsync(int id);

        Task<MatchResultViewModel?> GetResultFormAsync(int id);

        // Saves the winner and pays out the winning bets. Returns an error message, or null on success.
        Task<string?> SetResultAsync(MatchResultViewModel model);
    }
}
