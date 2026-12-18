using Exam.Data;
using Exam.Models;
using Microsoft.EntityFrameworkCore;

namespace Exam.Tests
{
    public static class TestDbContextFactory
    {
        // Seeded data from the entity configurations: teams 1-4, tournaments 1-2, matches 1-8 and the admin user.
        public const string AdminUserId = "9e58066f-d7ab-405f-9637-513808e8b9fa";

        public const string PlayerUserId = "test-player";

        public static ApplicationDbContext Create()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            context.Users.Add(new User
            {
                Id = PlayerUserId,
                UserName = "player@example.com",
                Email = "player@example.com",
                WalletBalance = 5000
            });

            context.SaveChanges();

            return context;
        }

        public static Bet AddBet(ApplicationDbContext context, string userId, int matchId, int teamId, int amount)
        {
            var bet = new Bet
            {
                UserId = userId,
                MatchId = matchId,
                TeamId = teamId,
                Amount = amount,
                PlacedAt = new DateTime(2026, 12, 1)
            };

            context.Bets.Add(bet);
            context.SaveChanges();

            return bet;
        }
    }
}
