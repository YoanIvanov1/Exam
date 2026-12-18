using Exam.Data;
using Exam.Models;
using Exam.Services.Contracts;
using Exam.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Exam.Services
{
    public class TournamentService : ITournamentService
    {
        private readonly ApplicationDbContext _context;

        public TournamentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TournamentViewModel>> GetAllAsync()
        {
            return await _context.Tournaments
                .AsNoTracking()
                .OrderBy(t => t.StartDate)
                .Select(t => new TournamentViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    Region = t.Region,
                    StartDate = t.StartDate,
                    EndDate = t.EndDate,
                    MatchesCount = t.Matches.Count
                })
                .ToListAsync();
        }

        public async Task<TournamentViewModel?> GetByIdAsync(int id)
        {
            return await _context.Tournaments
                .AsNoTracking()
                .Where(t => t.Id == id)
                .Select(t => new TournamentViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    Region = t.Region,
                    StartDate = t.StartDate,
                    EndDate = t.EndDate,
                    MatchesCount = t.Matches.Count
                })
                .FirstOrDefaultAsync();
        }

        public async Task<TournamentFormViewModel?> GetEditFormAsync(int id)
        {
            return await _context.Tournaments
                .AsNoTracking()
                .Where(t => t.Id == id)
                .Select(t => new TournamentFormViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    Region = t.Region,
                    StartDate = t.StartDate,
                    EndDate = t.EndDate
                })
                .FirstOrDefaultAsync();
        }

        public async Task<string?> CreateAsync(TournamentFormViewModel model)
        {
            var error = await ValidateAsync(model);

            if (error != null)
            {
                return error;
            }

            var tournament = new Tournament
            {
                Name = model.Name.Trim(),
                Region = model.Region.Trim(),
                StartDate = model.StartDate!.Value,
                EndDate = model.EndDate!.Value
            };

            _context.Tournaments.Add(tournament);
            await _context.SaveChangesAsync();

            return null;
        }

        public async Task<string?> EditAsync(TournamentFormViewModel model)
        {
            var tournament = await _context.Tournaments
                .Include(t => t.Matches)
                .FirstOrDefaultAsync(t => t.Id == model.Id);

            if (tournament == null)
            {
                return "The tournament could not be found.";
            }

            var error = await ValidateAsync(model);

            if (error != null)
            {
                return error;
            }

            bool matchOutsideDates = tournament.Matches
                .Any(m => m.Date < model.StartDate || m.Date > model.EndDate);

            if (matchOutsideDates)
            {
                return "Some matches of this tournament would fall outside the new dates. Move those matches first.";
            }

            tournament.Name = model.Name.Trim();
            tournament.Region = model.Region.Trim();
            tournament.StartDate = model.StartDate!.Value;
            tournament.EndDate = model.EndDate!.Value;

            await _context.SaveChangesAsync();

            return null;
        }

        public async Task<string?> DeleteAsync(int id)
        {
            var tournament = await _context.Tournaments.FindAsync(id);

            if (tournament == null)
            {
                return "The tournament could not be found.";
            }

            bool hasMatches = await _context.Matches.AnyAsync(m => m.TournamentId == id);

            if (hasMatches)
            {
                return $"{tournament.Name} can't be deleted because it still has matches. Delete its matches first.";
            }

            _context.Tournaments.Remove(tournament);
            await _context.SaveChangesAsync();

            return null;
        }

        private async Task<string?> ValidateAsync(TournamentFormViewModel model)
        {
            if (model.EndDate < model.StartDate)
            {
                return "The end date can't be before the start date.";
            }

            string trimmedName = model.Name.Trim();

            bool nameExists = await _context.Tournaments
                .AnyAsync(t => t.Name == trimmedName && t.Id != model.Id);

            if (nameExists)
            {
                return $"A tournament named {trimmedName} already exists.";
            }

            return null;
        }
    }
}
