using Exam.Common;
using Exam.Data;
using Exam.Models;
using Exam.Services.Contracts;
using Exam.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Exam.Services
{
    public class MatchService : IMatchService
    {
        private readonly ApplicationDbContext _context;

        public MatchService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MatchViewModel>> GetAllAsync()
        {
            return await _context.Matches
                .AsNoTracking()
                .OrderBy(m => m.Date)
                .Select(m => new MatchViewModel
                {
                    Id = m.Id,
                    TeamA = m.TeamA.Name,
                    TeamB = m.TeamB.Name,
                    Tournament = m.Tournament.Name,
                    Winner = m.WinnerTeam != null ? m.WinnerTeam.Name : null,
                    Date = m.Date,
                    Location = m.Location
                })
                .ToListAsync();
        }

        public async Task<MatchListViewModel> GetPagedAsync(string? searchTerm, int? tournamentId, int page)
        {
            var query = _context.Matches.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string term = searchTerm.Trim();

                query = query.Where(m =>
                    m.TeamA.Name.Contains(term) ||
                    m.TeamB.Name.Contains(term) ||
                    m.Tournament.Name.Contains(term) ||
                    m.Location.Contains(term));
            }

            if (tournamentId != null)
            {
                query = query.Where(m => m.TournamentId == tournamentId);
            }

            int totalItems = await query.CountAsync();
            int totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)MatchListViewModel.PageSize));
            int currentPage = Math.Clamp(page, 1, totalPages);

            var matches = await query
                .OrderBy(m => m.Date)
                .ThenBy(m => m.Id)
                .Skip((currentPage - 1) * MatchListViewModel.PageSize)
                .Take(MatchListViewModel.PageSize)
                .Select(m => new MatchViewModel
                {
                    Id = m.Id,
                    TeamA = m.TeamA.Name,
                    TeamB = m.TeamB.Name,
                    Tournament = m.Tournament.Name,
                    Winner = m.WinnerTeam != null ? m.WinnerTeam.Name : null,
                    Date = m.Date,
                    Location = m.Location
                })
                .ToListAsync();

            var tournaments = await _context.Tournaments
                .AsNoTracking()
                .OrderBy(t => t.StartDate)
                .Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.Name
                })
                .ToListAsync();

            return new MatchListViewModel
            {
                Matches = matches,
                Tournaments = tournaments,
                SearchTerm = searchTerm,
                TournamentId = tournamentId,
                CurrentPage = currentPage,
                TotalPages = totalPages,
                TotalItems = totalItems
            };
        }

        public async Task<MatchViewModel?> GetByIdAsync(int id)
        {
            return await _context.Matches
                .AsNoTracking()
                .Where(m => m.Id == id)
                .Select(m => new MatchViewModel
                {
                    Id = m.Id,
                    TeamA = m.TeamA.Name,
                    TeamB = m.TeamB.Name,
                    Tournament = m.Tournament.Name,
                    Winner = m.WinnerTeam != null ? m.WinnerTeam.Name : null,
                    Date = m.Date,
                    Location = m.Location
                })
                .FirstOrDefaultAsync();
        }

        public async Task<MatchFormViewModel?> GetEditFormAsync(int id)
        {
            var model = await _context.Matches
                .AsNoTracking()
                .Where(m => m.Id == id)
                .Select(m => new MatchFormViewModel
                {
                    Id = m.Id,
                    TeamAId = m.TeamAId,
                    TeamBId = m.TeamBId,
                    TournamentId = m.TournamentId,
                    Date = m.Date,
                    Location = m.Location
                })
                .FirstOrDefaultAsync();

            if (model != null)
            {
                await LoadOptionsAsync(model);
            }

            return model;
        }

        public async Task LoadOptionsAsync(MatchFormViewModel model)
        {
            model.Teams = await _context.Teams
                .AsNoTracking()
                .OrderBy(t => t.Name)
                .Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.Name
                })
                .ToListAsync();

            model.Tournaments = await _context.Tournaments
                .AsNoTracking()
                .OrderBy(t => t.StartDate)
                .Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.Name
                })
                .ToListAsync();
        }

        public async Task<string?> CreateAsync(MatchFormViewModel model)
        {
            var error = await ValidateAsync(model);

            if (error != null)
            {
                return error;
            }

            var match = new Match
            {
                TeamAId = model.TeamAId!.Value,
                TeamBId = model.TeamBId!.Value,
                TournamentId = model.TournamentId!.Value,
                Date = model.Date!.Value,
                Location = model.Location
            };

            _context.Matches.Add(match);
            await _context.SaveChangesAsync();

            return null;
        }

        public async Task<string?> EditAsync(MatchFormViewModel model)
        {
            var match = await _context.Matches
                .Include(m => m.Bets)
                .FirstOrDefaultAsync(m => m.Id == model.Id);

            if (match == null)
            {
                return "The match could not be found.";
            }

            if (match.WinnerTeamId != null)
            {
                return "A match with a result can't be edited.";
            }

            var error = await ValidateAsync(model);

            if (error != null)
            {
                return error;
            }

            bool teamsChanged = match.TeamAId != model.TeamAId || match.TeamBId != model.TeamBId;

            if (teamsChanged && match.Bets.Any())
            {
                return "The teams can't be changed because there are already bets on this match.";
            }

            match.TeamAId = model.TeamAId!.Value;
            match.TeamBId = model.TeamBId!.Value;
            match.TournamentId = model.TournamentId!.Value;
            match.Date = model.Date!.Value;
            match.Location = model.Location;

            await _context.SaveChangesAsync();

            return null;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var match = await _context.Matches
                .Include(m => m.Bets)
                .ThenInclude(b => b.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (match == null)
            {
                return false;
            }

            if (match.WinnerTeamId != null)
            {
                return false;
            }

            foreach (var bet in match.Bets)
            {
                bet.User.WalletBalance += bet.Amount;
            }

            _context.Matches.Remove(match);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<MatchResultViewModel?> GetResultFormAsync(int id)
        {
            return await _context.Matches
                .AsNoTracking()
                .Where(m => m.Id == id && m.WinnerTeamId == null)
                .Select(m => new MatchResultViewModel
                {
                    MatchId = m.Id,
                    TeamAId = m.TeamAId,
                    TeamA = m.TeamA.Name,
                    TeamBId = m.TeamBId,
                    TeamB = m.TeamB.Name
                })
                .FirstOrDefaultAsync();
        }

        public async Task<string?> SetResultAsync(MatchResultViewModel model)
        {
            var match = await _context.Matches
                .Include(m => m.Bets)
                .ThenInclude(b => b.User)
                .FirstOrDefaultAsync(m => m.Id == model.MatchId);

            if (match == null)
            {
                return "The match could not be found.";
            }

            if (match.WinnerTeamId != null)
            {
                return "This match already has a result.";
            }

            if (model.WinnerTeamId != match.TeamAId && model.WinnerTeamId != match.TeamBId)
            {
                return "The winner must be one of the two teams in this match.";
            }

            match.WinnerTeamId = model.WinnerTeamId;

            foreach (var bet in match.Bets.Where(b => b.TeamId == match.WinnerTeamId))
            {
                bet.User.WalletBalance += bet.Amount * BettingRules.WinMultiplier;
            }

            await _context.SaveChangesAsync();

            return null;
        }

        private async Task<string?> ValidateAsync(MatchFormViewModel model)
        {
            if (model.TeamAId == model.TeamBId)
            {
                return "Please choose two different teams.";
            }

            int teamsFound = await _context.Teams
                .CountAsync(t => t.Id == model.TeamAId || t.Id == model.TeamBId);

            if (teamsFound != 2)
            {
                return "The selected teams could not be found.";
            }

            var tournament = await _context.Tournaments.FindAsync(model.TournamentId);

            if (tournament == null)
            {
                return "The selected tournament could not be found.";
            }

            if (model.Date < tournament.StartDate || model.Date > tournament.EndDate)
            {
                return $"The date must be between {tournament.StartDate:MMMM dd, yyyy} and {tournament.EndDate:MMMM dd, yyyy} for this tournament.";
            }

            return null;
        }
    }
}
