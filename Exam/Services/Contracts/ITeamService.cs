using Exam.ViewModels;

namespace Exam.Services.Contracts
{
    public interface ITeamService
    {
        Task<IEnumerable<TeamViewModel>> GetAllAsync();

        Task<TeamViewModel?> GetByIdAsync(int id);

        Task<TeamFormViewModel?> GetEditFormAsync(int id);

        // Returns an error message, or null when the team was saved.
        Task<string?> CreateAsync(TeamFormViewModel model);

        // Returns an error message, or null when the team was updated.
        Task<string?> EditAsync(TeamFormViewModel model);

        // Returns an error message, or null when the team was deleted.
        Task<string?> DeleteAsync(int id);
    }
}
