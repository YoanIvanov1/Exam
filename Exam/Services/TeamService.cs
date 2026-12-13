using Exam.Data;
using Exam.Models;
using Exam.Services.Contracts;
using Exam.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Exam.Services
{
    public class TeamService : ITeamService
    {
        private readonly ApplicationDbContext _context;

        public TeamService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TeamViewModel>> GetAllAsync()
        {
            return await _context.Teams
                .AsNoTracking()
                .OrderBy(t => t.Ranking)
                .Select(t => new TeamViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    Region = t.Region,
                    Ranking = t.Ranking
                })
                .ToListAsync();
        }

        public async Task<TeamViewModel?> GetByIdAsync(int id)
        {
            return await _context.Teams
                .AsNoTracking()
                .Where(t => t.Id == id)
                .Select(t => new TeamViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    Region = t.Region,
                    Ranking = t.Ranking
                })
                .FirstOrDefaultAsync();
        }

        public async Task<TeamFormViewModel?> GetEditFormAsync(int id)
        {
            return await _context.Teams
                .AsNoTracking()
                .Where(t => t.Id == id)
                .Select(t => new TeamFormViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    Region = t.Region,
                    Ranking = t.Ranking
                })
                .FirstOrDefaultAsync();
        }

        public async Task<string?> CreateAsync(TeamFormViewModel model)
        {
            if (await NameExistsAsync(model.Name, model.Id))
            {
                return $"A team named {model.Name.Trim()} already exists.";
            }

            var team = new Team
            {
                Name = model.Name.Trim(),
                Region = model.Region.Trim(),
                Ranking = model.Ranking!.Value
            };

            _context.Teams.Add(team);
            await _context.SaveChangesAsync();

            return null;
        }

        public async Task<string?> EditAsync(TeamFormViewModel model)
        {
            var team = await _context.Teams.FindAsync(model.Id);

            if (team == null)
            {
                return "The team could not be found.";
            }

            if (await NameExistsAsync(model.Name, model.Id))
            {
                return $"A team named {model.Name.Trim()} already exists.";
            }

            team.Name = model.Name.Trim();
            team.Region = model.Region.Trim();
            team.Ranking = model.Ranking!.Value;

            await _context.SaveChangesAsync();

            return null;
        }

        public async Task<string?> DeleteAsync(int id)
        {
            var team = await _context.Teams.FindAsync(id);

            if (team == null)
            {
                return "The team could not be found.";
            }

            bool hasMatches = await _context.Matches
                .AnyAsync(m => m.TeamAId == id || m.TeamBId == id);

            if (hasMatches)
            {
                return $"{team.Name} can't be deleted because it still has matches. Delete its matches first.";
            }

            _context.Teams.Remove(team);
            await _context.SaveChangesAsync();

            return null;
        }

        private async Task<bool> NameExistsAsync(string name, int excludedId)
        {
            string trimmedName = name.Trim();

            return await _context.Teams
                .AnyAsync(t => t.Name == trimmedName && t.Id != excludedId);
        }
    }
}
