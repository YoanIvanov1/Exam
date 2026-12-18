using Exam.Data;
using Exam.Services;

namespace Exam.Tests.Services
{
    public class DashboardAndAccountServiceTests
    {
        private readonly ApplicationDbContext _context;

        public DashboardAndAccountServiceTests()
        {
            _context = TestDbContextFactory.Create();
        }

        [Fact]
        public async Task GetStatisticsAsync_CountsAllRecordsAndBetAmounts()
        {
            TestDbContextFactory.AddBet(_context, TestDbContextFactory.PlayerUserId, 1, 1, 100);
            TestDbContextFactory.AddBet(_context, TestDbContextFactory.AdminUserId, 2, 3, 250);

            var statistics = await new DashboardService(_context).GetStatisticsAsync();

            Assert.Equal(2, statistics.UsersCount);
            Assert.Equal(4, statistics.TeamsCount);
            Assert.Equal(2, statistics.TournamentsCount);
            Assert.Equal(8, statistics.MatchesCount);
            Assert.Equal(2, statistics.BetsCount);
            Assert.Equal(350, statistics.TotalBetAmount);
        }

        [Fact]
        public async Task GetProfileAsync_ReturnsWalletAndBetCount()
        {
            TestDbContextFactory.AddBet(_context, TestDbContextFactory.PlayerUserId, 1, 1, 100);

            var profile = await new AccountService(_context).GetProfileAsync(TestDbContextFactory.PlayerUserId);

            Assert.NotNull(profile);
            Assert.Equal("player@example.com", profile.Email);
            Assert.Equal(5000, profile.WalletBalance);
            Assert.Equal(1, profile.BetsCount);
        }

        [Fact]
        public async Task GetProfileAsync_ReturnsNullForUnknownUser()
        {
            Assert.Null(await new AccountService(_context).GetProfileAsync("unknown"));
        }
    }
}
