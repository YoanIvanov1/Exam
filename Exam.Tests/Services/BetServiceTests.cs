using Exam.Data;
using Exam.Services;
using Exam.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Exam.Tests.Services
{
    public class BetServiceTests
    {
        private const string PlayerId = TestDbContextFactory.PlayerUserId;
        private const string OtherUserId = TestDbContextFactory.AdminUserId;

        private readonly ApplicationDbContext _context;
        private readonly BetService _betService;

        public BetServiceTests()
        {
            _context = TestDbContextFactory.Create();
            _betService = new BetService(_context);
        }

        private async Task<int> GetPlayerBalanceAsync()
        {
            var player = await _context.Users.AsNoTracking().FirstAsync(u => u.Id == PlayerId);

            return player.WalletBalance;
        }

        private async Task FinishMatchAsync(int matchId, int winnerTeamId)
        {
            var match = await _context.Matches.FindAsync(matchId);
            match!.WinnerTeamId = winnerTeamId;
            await _context.SaveChangesAsync();
        }

        [Fact]
        public async Task GetUserBetsAsync_ReturnsOnlyTheUsersBetsWithStatus()
        {
            TestDbContextFactory.AddBet(_context, PlayerId, 1, 1, 100);
            TestDbContextFactory.AddBet(_context, PlayerId, 2, 4, 50);
            TestDbContextFactory.AddBet(_context, OtherUserId, 1, 2, 70);
            await FinishMatchAsync(2, 3);

            var bets = (await _betService.GetUserBetsAsync(PlayerId)).ToList();

            Assert.Equal(2, bets.Count);
            Assert.Contains(bets, b => b.MatchTitle == "LR vs G2" && b.Status == "Pending");
            Assert.Contains(bets, b => b.Team == "KC" && b.Status == "Lost");
        }

        [Fact]
        public async Task GetUserBetAsync_ReturnsWonBetAndHidesOtherUsersBets()
        {
            var bet = TestDbContextFactory.AddBet(_context, PlayerId, 1, 1, 100);
            await FinishMatchAsync(1, 1);

            var result = await _betService.GetUserBetAsync(bet.Id, PlayerId);

            Assert.NotNull(result);
            Assert.Equal("Won", result.Status);
            Assert.Null(await _betService.GetUserBetAsync(bet.Id, OtherUserId));
        }

        [Fact]
        public async Task GetCreateFormAsync_ReturnsTeamsForOpenMatchOnly()
        {
            var form = await _betService.GetCreateFormAsync(1);

            Assert.NotNull(form);
            Assert.Equal("LR", form.TeamA);
            Assert.Equal("G2", form.TeamB);

            await FinishMatchAsync(1, 1);

            Assert.Null(await _betService.GetCreateFormAsync(1));
            Assert.Null(await _betService.GetCreateFormAsync(999));
        }

        [Fact]
        public async Task GetEditFormAsync_ReturnsFormForOwnerOnly()
        {
            var bet = TestDbContextFactory.AddBet(_context, PlayerId, 1, 2, 100);

            var form = await _betService.GetEditFormAsync(bet.Id, PlayerId);

            Assert.NotNull(form);
            Assert.Equal(2, form.TeamId);
            Assert.Equal(100, form.Amount);
            Assert.Null(await _betService.GetEditFormAsync(bet.Id, OtherUserId));
        }

        [Fact]
        public async Task CreateAsync_PlacesBetAndChargesWallet()
        {
            var model = new BetFormViewModel { MatchId = 1, TeamId = 1, Amount = 300 };

            var error = await _betService.CreateAsync(model, PlayerId);

            Assert.Null(error);
            Assert.Equal(4700, await GetPlayerBalanceAsync());
            Assert.Equal(1, await _context.Bets.CountAsync());
        }

        [Fact]
        public async Task CreateAsync_RejectsUnknownMatch()
        {
            var model = new BetFormViewModel { MatchId = 999, TeamId = 1, Amount = 100 };

            Assert.Equal("The selected match could not be found.", await _betService.CreateAsync(model, PlayerId));
        }

        [Fact]
        public async Task CreateAsync_RejectsFinishedMatch()
        {
            await FinishMatchAsync(1, 1);
            var model = new BetFormViewModel { MatchId = 1, TeamId = 1, Amount = 100 };

            Assert.Equal("This match is already finished.", await _betService.CreateAsync(model, PlayerId));
        }

        [Fact]
        public async Task CreateAsync_RejectsTeamNotInMatch()
        {
            var model = new BetFormViewModel { MatchId = 1, TeamId = 3, Amount = 100 };

            Assert.Equal("Please choose one of the two teams in this match.", await _betService.CreateAsync(model, PlayerId));
        }

        [Fact]
        public async Task CreateAsync_RejectsAmountAboveBalance()
        {
            var model = new BetFormViewModel { MatchId = 1, TeamId = 1, Amount = 6000 };

            var error = await _betService.CreateAsync(model, PlayerId);

            Assert.Equal("You don't have enough tokens. Your balance is 5000.", error);
            Assert.Equal(5000, await GetPlayerBalanceAsync());
        }

        [Fact]
        public async Task EditAsync_ChargesOnlyTheDifference()
        {
            await _betService.CreateAsync(new BetFormViewModel { MatchId = 1, TeamId = 1, Amount = 300 }, PlayerId);
            var bet = await _context.Bets.AsNoTracking().FirstAsync();

            var error = await _betService.EditAsync(new BetFormViewModel { Id = bet.Id, TeamId = 2, Amount = 500 }, PlayerId);

            Assert.Null(error);
            Assert.Equal(4500, await GetPlayerBalanceAsync());
            var updated = await _context.Bets.AsNoTracking().FirstAsync();
            Assert.Equal(2, updated.TeamId);
            Assert.Equal(500, updated.Amount);
        }

        [Fact]
        public async Task EditAsync_RefundsWhenAmountIsLowered()
        {
            await _betService.CreateAsync(new BetFormViewModel { MatchId = 1, TeamId = 1, Amount = 300 }, PlayerId);
            var bet = await _context.Bets.AsNoTracking().FirstAsync();

            await _betService.EditAsync(new BetFormViewModel { Id = bet.Id, TeamId = 1, Amount = 100 }, PlayerId);

            Assert.Equal(4900, await GetPlayerBalanceAsync());
        }

        [Fact]
        public async Task EditAsync_RejectsOtherUsersBet()
        {
            var bet = TestDbContextFactory.AddBet(_context, OtherUserId, 1, 1, 100);

            var error = await _betService.EditAsync(new BetFormViewModel { Id = bet.Id, TeamId = 1, Amount = 200 }, PlayerId);

            Assert.Equal("The bet could not be found.", error);
        }

        [Fact]
        public async Task EditAsync_RejectsFinishedMatchWrongTeamAndLowBalance()
        {
            var bet = TestDbContextFactory.AddBet(_context, PlayerId, 1, 1, 100);
            var finishedBet = TestDbContextFactory.AddBet(_context, PlayerId, 2, 3, 100);
            await FinishMatchAsync(2, 3);

            Assert.Equal("Please choose one of the two teams in this match.",
                await _betService.EditAsync(new BetFormViewModel { Id = bet.Id, TeamId = 4, Amount = 100 }, PlayerId));
            Assert.Equal("You don't have enough tokens. Your balance is 5000.",
                await _betService.EditAsync(new BetFormViewModel { Id = bet.Id, TeamId = 1, Amount = 5101 }, PlayerId));
            Assert.Equal("This match is already finished, so the bet can't be changed.",
                await _betService.EditAsync(new BetFormViewModel { Id = finishedBet.Id, TeamId = 3, Amount = 50 }, PlayerId));
        }

        [Fact]
        public async Task DeleteAsync_RemovesBetAndRefundsWallet()
        {
            await _betService.CreateAsync(new BetFormViewModel { MatchId = 1, TeamId = 1, Amount = 300 }, PlayerId);
            var bet = await _context.Bets.AsNoTracking().FirstAsync();

            bool deleted = await _betService.DeleteAsync(bet.Id, PlayerId);

            Assert.True(deleted);
            Assert.Equal(5000, await GetPlayerBalanceAsync());
            Assert.Equal(0, await _context.Bets.CountAsync());
        }

        [Fact]
        public async Task DeleteAsync_ReturnsFalseForOtherUserOrFinishedMatch()
        {
            var otherBet = TestDbContextFactory.AddBet(_context, OtherUserId, 1, 1, 100);
            var finishedBet = TestDbContextFactory.AddBet(_context, PlayerId, 2, 3, 100);
            await FinishMatchAsync(2, 3);

            Assert.False(await _betService.DeleteAsync(otherBet.Id, PlayerId));
            Assert.False(await _betService.DeleteAsync(finishedBet.Id, PlayerId));
            Assert.Equal(2, await _context.Bets.CountAsync());
        }
    }
}
