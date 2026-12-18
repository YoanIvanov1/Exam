using Exam.ViewModels;

namespace Exam.Services.Contracts
{
    public interface ITournamentService
    {
        Task<IEnumerable<TournamentViewModel>> GetAllAsync();

        Task<TournamentViewModel?> GetByIdAsync(int id);

        Task<TournamentFormViewModel?> GetEditFormAsync(int id);

        // Returns an error message, or null when the tournament was saved.
        Task<string?> CreateAsync(TournamentFormViewModel model);

        // Returns an error message, or null when the tournament was updated.
        Task<string?> EditAsync(TournamentFormViewModel model);

        // Returns an error message, or null when the tournament was deleted.
        Task<string?> DeleteAsync(int id);
    }
}
