using Exam.Data;
using Exam.Services;
using Exam.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Exam.Tests.Services
{
    public class MatchServiceTests
    {
        private readonly ApplicationDbContext _context;
        private readonly MatchService _matchService;

        public MatchServiceTests()
        {
            _context = TestDbContextFactory.Create();
            _matchService = new MatchService(_context);
        }

        private static MatchFormViewModel ValidForm()
        {
            return new MatchFormViewModel
            {
                TeamAId = 1,
                TeamBId = 2,
                TournamentId = 1,
                Date = new DateTime(2027, 2, 1),
                Location = "Arena"
            };
        }

        [Fact]
        public async Task GetAllAsync_ReturnsSeededMatchesOrderedByDate()
        {
            var matches = (await _matchService.GetAllAsync()).ToList();

            Assert.Equal(8, matches.Count);
            Assert.Equal(matches.OrderBy(m => m.Date).Select(m => m.Id), matches.Select(m => m.Id));
        }

        [Fact]
        public async Task GetPagedAsync_ReturnsFirstPageWithPageSizeItems()
        {
            var result = await _matchService.GetPagedAsync(null, null, 1);

            Assert.Equal(MatchListViewModel.PageSize, result.Matches.Count());
            Assert.Equal(8, result.TotalItems);
            Assert.Equal(2, result.TotalPages);
            Assert.True(result.HasNextPage);
            Assert.False(result.HasPreviousPage);
        }

        [Theory]
        [InlineData(99, 2)]
        [InlineData(0, 1)]
        [InlineData(-5, 1)]
        public async Task GetPagedAsync_ClampsInvalidPageNumbers(int page, int expectedPage)
        {
            var result = await _matchService.GetPagedAsync(null, null, page);

            Assert.Equal(expectedPage, result.CurrentPage);
        }

        [Fact]
        public async Task GetPagedAsync_FiltersBySearchTermAndTournament()
        {
            var result = await _matchService.GetPagedAsync("LR", 1, 1);

            Assert.Equal(2, result.TotalItems);
            Assert.All(result.Matches, m => Assert.True(m.TeamA == "LR" || m.TeamB == "LR"));
            Assert.Equal("tournamentId", result.GetRouteValues().Keys.Last());
        }

        [Fact]
        public async Task GetPagedAsync_ReturnsEmptyListWhenNothingMatches()
        {
            var result = await _matchService.GetPagedAsync("nothing", null, 1);

            Assert.Empty(result.Matches);
            Assert.Equal(1, result.TotalPages);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsMatchWithTeamNames()
        {
            var match = await _matchService.GetByIdAsync(1);

            Assert.NotNull(match);
            Assert.Equal("LR", match.TeamA);
            Assert.Equal("G2", match.TeamB);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNullForUnknownMatch()
        {
            Assert.Null(await _matchService.GetByIdAsync(999));
        }

        [Fact]
        public async Task GetEditFormAsync_ReturnsFormWithOptions()
        {
            var form = await _matchService.GetEditFormAsync(1);

            Assert.NotNull(form);
            Assert.Equal(1, form.TeamAId);
            Assert.Equal(4, form.Teams.Count());
            Assert.Equal(2, form.Tournaments.Count());
        }

        [Fact]
        public async Task CreateAsync_AddsMatchWhenValid()
        {
            var error = await _matchService.CreateAsync(ValidForm());

            Assert.Null(error);
            Assert.Equal(9, await _context.Matches.CountAsync());
        }

        [Fact]
        public async Task CreateAsync_RejectsSameTeams()
        {
            var model = ValidForm();
            model.TeamBId = model.TeamAId;

            var error = await _matchService.CreateAsync(model);

            Assert.Equal("Please choose two different teams.", error);
        }

        [Fact]
        public async Task CreateAsync_RejectsUnknownTeam()
        {
            var model = ValidForm();
            model.TeamBId = 999;

            var error = await _matchService.CreateAsync(model);

            Assert.Equal("The selected teams could not be found.", error);
        }

        [Fact]
        public async Task CreateAsync_RejectsUnknownTournament()
        {
            var model = ValidForm();
            model.TournamentId = 999;

            var error = await _matchService.CreateAsync(model);

            Assert.Equal("The selected tournament could not be found.", error);
        }

        [Fact]
        public async Task CreateAsync_RejectsDateOutsideTournament()
        {
            var model = ValidForm();
            model.Date = new DateTime(2027, 5, 1);

            var error = await _matchService.CreateAsync(model);

            Assert.StartsWith("The date must be between", error);
            Assert.Equal(8, await _context.Matches.CountAsync());
        }

        [Fact]
        public async Task EditAsync_UpdatesMatch()
        {
            var model = ValidForm();
            model.Id = 1;
            model.Location = "New Arena";

            var error = await _matchService.EditAsync(model);

            Assert.Null(error);
            Assert.Equal("New Arena", (await _context.Matches.FindAsync(1))!.Location);
        }

        [Fact]
        public async Task EditAsync_ReturnsErrorForUnknownMatch()
        {
            var model = ValidForm();
            model.Id = 999;

            Assert.Equal("The match could not be found.", await _matchService.EditAsync(model));
        }

        [Fact]
        public async Task EditAsync_BlocksTeamChangeWhenMatchHasBets()
        {
            TestDbContextFactory.AddBet(_context, TestDbContextFactory.PlayerUserId, 1, 1, 100);

            var model = ValidForm();
            model.Id = 1;
            model.TeamBId = 3;

            var error = await _matchService.EditAsync(model);

            Assert.Equal("The teams can't be changed because there are already bets on this match.", error);
        }

        [Fact]
        public async Task EditAsync_BlocksFinishedMatch()
        {
            var match = await _context.Matches.FindAsync(1);
            match!.WinnerTeamId = 1;
            await _context.SaveChangesAsync();

            var model = ValidForm();
            model.Id = 1;

            Assert.Equal("A match with a result can't be edited.", await _matchService.EditAsync(model));
        }

        [Fact]
        public async Task DeleteAsync_RemovesMatchAndRefundsBets()
        {
            TestDbContextFactory.AddBet(_context, TestDbContextFactory.PlayerUserId, 1, 1, 300);
            var player = await _context.Users.FindAsync(TestDbContextFactory.PlayerUserId);
            player!.WalletBalance -= 300;
            await _context.SaveChangesAsync();

            bool deleted = await _matchService.DeleteAsync(1);

            Assert.True(deleted);
            Assert.Null(await _context.Matches.FindAsync(1));
            Assert.Equal(5000, player.WalletBalance);
        }

        [Fact]
        public async Task DeleteAsync_ReturnsFalseForUnknownOrFinishedMatch()
        {
            var match = await _context.Matches.FindAsync(2);
            match!.WinnerTeamId = 3;
            await _context.SaveChangesAsync();

            Assert.False(await _matchService.DeleteAsync(999));
            Assert.False(await _matchService.DeleteAsync(2));
        }

        [Fact]
        public async Task GetResultFormAsync_ReturnsNullForFinishedMatch()
        {
            Assert.NotNull(await _matchService.GetResultFormAsync(1));

            var match = await _context.Matches.FindAsync(1);
            match!.WinnerTeamId = 1;
            await _context.SaveChangesAsync();

            Assert.Null(await _matchService.GetResultFormAsync(1));
        }

        [Fact]
        public async Task SetResultAsync_PaysWinningBetsOnly()
        {
            TestDbContextFactory.AddBet(_context, TestDbContextFactory.PlayerUserId, 1, 1, 200);
            TestDbContextFactory.AddBet(_context, TestDbContextFactory.AdminUserId, 1, 2, 100);

            var error = await _matchService.SetResultAsync(new MatchResultViewModel { MatchId = 1, WinnerTeamId = 1 });

            Assert.Null(error);
            Assert.Equal(5400, (await _context.Users.FindAsync(TestDbContextFactory.PlayerUserId))!.WalletBalance);
            Assert.Equal(5000, (await _context.Users.FindAsync(TestDbContextFactory.AdminUserId))!.WalletBalance);
            Assert.Equal(1, (await _context.Matches.FindAsync(1))!.WinnerTeamId);
        }

        [Fact]
        public async Task SetResultAsync_RejectsTeamNotInMatch()
        {
            var error = await _matchService.SetResultAsync(new MatchResultViewModel { MatchId = 1, WinnerTeamId = 3 });

            Assert.Equal("The winner must be one of the two teams in this match.", error);
        }

        [Fact]
        public async Task SetResultAsync_RejectsSecondResultAndUnknownMatch()
        {
            await _matchService.SetResultAsync(new MatchResultViewModel { MatchId = 1, WinnerTeamId = 1 });

            Assert.Equal("This match already has a result.",
                await _matchService.SetResultAsync(new MatchResultViewModel { MatchId = 1, WinnerTeamId = 2 }));
            Assert.Equal("The match could not be found.",
                await _matchService.SetResultAsync(new MatchResultViewModel { MatchId = 999, WinnerTeamId = 1 }));
        }
    }
}
