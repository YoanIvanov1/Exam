using Exam.Data;
using Exam.Models;
using Exam.Services.Contracts;
using Exam.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Exam.Services
{
    public class BetService : IBetService
    {
        private readonly ApplicationDbContext _context;

        public BetService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BetViewModel>> GetUserBetsAsync(string userId)
        {
            return await _context.Bets
                .AsNoTracking()
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.PlacedAt)
                .Select(b => new BetViewModel
                {
                    Id = b.Id,
                    MatchTitle = b.Match.TeamA.Name + " vs " + b.Match.TeamB.Name,
                    MatchDate = b.Match.Date,
                    Team = b.Team.Name,
                    Amount = b.Amount,
                    Status = b.Match.WinnerTeamId == null ? "Pending" : b.Match.WinnerTeamId == b.TeamId ? "Won" : "Lost",
                    PlacedAt = b.PlacedAt
                })
                .ToListAsync();
        }

        public async Task<BetViewModel?> GetUserBetAsync(int id, string userId)
        {
            return await _context.Bets
                .AsNoTracking()
                .Where(b => b.Id == id && b.UserId == userId)
                .Select(b => new BetViewModel
                {
                    Id = b.Id,
                    MatchTitle = b.Match.TeamA.Name + " vs " + b.Match.TeamB.Name,
                    MatchDate = b.Match.Date,
                    Team = b.Team.Name,
                    Amount = b.Amount,
                    Status = b.Match.WinnerTeamId == null ? "Pending" : b.Match.WinnerTeamId == b.TeamId ? "Won" : "Lost",
                    PlacedAt = b.PlacedAt
                })
                .FirstOrDefaultAsync();
        }

        public async Task<BetFormViewModel?> GetCreateFormAsync(int matchId)
        {
            return await _context.Matches
                .AsNoTracking()
                .Where(m => m.Id == matchId && m.WinnerTeamId == null)
                .Select(m => new BetFormViewModel
                {
                    MatchId = m.Id,
                    TeamAId = m.TeamAId,
                    TeamA = m.TeamA.Name,
                    TeamBId = m.TeamBId,
                    TeamB = m.TeamB.Name,
                    TeamId = m.TeamAId
                })
                .FirstOrDefaultAsync();
        }

        public async Task<BetFormViewModel?> GetEditFormAsync(int id, string userId)
        {
            return await _context.Bets
                .AsNoTracking()
                .Where(b => b.Id == id && b.UserId == userId && b.Match.WinnerTeamId == null)
                .Select(b => new BetFormViewModel
                {
                    Id = b.Id,
                    MatchId = b.MatchId,
                    TeamAId = b.Match.TeamAId,
                    TeamA = b.Match.TeamA.Name,
                    TeamBId = b.Match.TeamBId,
                    TeamB = b.Match.TeamB.Name,
                    TeamId = b.TeamId,
                    Amount = b.Amount
                })
                .FirstOrDefaultAsync();
        }

        public async Task<string?> CreateAsync(BetFormViewModel model, string userId)
        {
            var match = await _context.Matches.FindAsync(model.MatchId);
            var user = await _context.Users.FindAsync(userId);

            if (match == null || user == null)
            {
                return "The selected match could not be found.";
            }

            if (match.WinnerTeamId != null)
            {
                return "This match is already finished.";
            }

            if (model.TeamId != match.TeamAId && model.TeamId != match.TeamBId)
            {
                return "Please choose one of the two teams in this match.";
            }

            if (user.WalletBalance < model.Amount)
            {
                return $"You don't have enough tokens. Your balance is {user.WalletBalance}.";
            }

            user.WalletBalance -= model.Amount;

            var bet = new Bet
            {
                UserId = userId,
                MatchId = match.Id,
                TeamId = model.TeamId,
                Amount = model.Amount,
                PlacedAt = DateTime.UtcNow
            };

            _context.Bets.Add(bet);
            await _context.SaveChangesAsync();

            return null;
        }

        public async Task<string?> EditAsync(BetFormViewModel model, string userId)
        {
            var bet = await _context.Bets
                .Include(b => b.Match)
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.Id == model.Id && b.UserId == userId);

            if (bet == null)
            {
                return "The bet could not be found.";
            }

            if (bet.Match.WinnerTeamId != null)
            {
                return "This match is already finished, so the bet can't be changed.";
            }

            if (model.TeamId != bet.Match.TeamAId && model.TeamId != bet.Match.TeamBId)
            {
                return "Please choose one of the two teams in this match.";
            }

            int difference = model.Amount - bet.Amount;

            if (difference > bet.User.WalletBalance)
            {
                return $"You don't have enough tokens. Your balance is {bet.User.WalletBalance}.";
            }

            bet.User.WalletBalance -= difference;
            bet.TeamId = model.TeamId;
            bet.Amount = model.Amount;

            await _context.SaveChangesAsync();

            return null;
        }

        public async Task<bool> DeleteAsync(int id, string userId)
        {
            var bet = await _context.Bets
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId && b.Match.WinnerTeamId == null);

            if (bet == null)
            {
                return false;
            }

            bet.User.WalletBalance += bet.Amount;

            _context.Bets.Remove(bet);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
