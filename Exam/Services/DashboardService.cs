using Exam.Data;
using Exam.Services.Contracts;
using Exam.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Exam.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardViewModel> GetStatisticsAsync()
        {
            return new DashboardViewModel
            {
                UsersCount = await _context.Users.CountAsync(),
                TeamsCount = await _context.Teams.CountAsync(),
                TournamentsCount = await _context.Tournaments.CountAsync(),
                MatchesCount = await _context.Matches.CountAsync(),
                BetsCount = await _context.Bets.CountAsync(),
                TotalBetAmount = await _context.Bets.SumAsync(b => b.Amount)
            };
        }
    }
}
