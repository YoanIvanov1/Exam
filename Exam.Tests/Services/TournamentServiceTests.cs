using Exam.Data;
using Exam.Models;
using Exam.Services;
using Exam.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Exam.Tests.Services
{
    public class TournamentServiceTests
    {
        private readonly ApplicationDbContext _context;
        private readonly TournamentService _tournamentService;

        public TournamentServiceTests()
        {
            _context = TestDbContextFactory.Create();
            _tournamentService = new TournamentService(_context);
        }

        private static TournamentFormViewModel ValidForm()
        {
            return new TournamentFormViewModel
            {
                Name = " Summer Split ",
                Region = " Europe ",
                StartDate = new DateTime(2027, 7, 1),
                EndDate = new DateTime(2027, 8, 31)
            };
        }

        [Fact]
        public async Task GetAllAsync_ReturnsTournamentsWithMatchCounts()
        {
            var tournaments = (await _tournamentService.GetAllAsync()).ToList();

            Assert.Equal(new[] { "Winter Split", "Spring Split" }, tournaments.Select(t => t.Name));
            Assert.All(tournaments, t => Assert.Equal(4, t.MatchesCount));
        }

        [Fact]
        public async Task GetByIdAsync_And_GetEditFormAsync_ReturnTournamentOrNull()
        {
            Assert.Equal("Spring Split", (await _tournamentService.GetByIdAsync(2))!.Name);
            Assert.Equal(new DateTime(2027, 4, 5), (await _tournamentService.GetEditFormAsync(2))!.StartDate);
            Assert.Null(await _tournamentService.GetByIdAsync(999));
            Assert.Null(await _tournamentService.GetEditFormAsync(999));
        }

        [Fact]
        public async Task CreateAsync_AddsTournamentWithTrimmedName()
        {
            var error = await _tournamentService.CreateAsync(ValidForm());

            Assert.Null(error);
            Assert.True(await _context.Tournaments.AnyAsync(t => t.Name == "Summer Split" && t.Region == "Europe"));
        }

        [Fact]
        public async Task CreateAsync_RejectsEndDateBeforeStartDate()
        {
            var model = ValidForm();
            model.EndDate = new DateTime(2027, 6, 1);

            Assert.Equal("The end date can't be before the start date.", await _tournamentService.CreateAsync(model));
        }

        [Fact]
        public async Task CreateAsync_RejectsDuplicateName()
        {
            var model = ValidForm();
            model.Name = "Winter Split ";

            Assert.Equal("A tournament named Winter Split already exists.", await _tournamentService.CreateAsync(model));
        }

        [Fact]
        public async Task EditAsync_UpdatesDatesThatStillContainAllMatches()
        {
            var model = new TournamentFormViewModel
            {
                Id = 1,
                Name = "Winter Split",
                Region = "Europe",
                StartDate = new DateTime(2027, 1, 1),
                EndDate = new DateTime(2027, 3, 31)
            };

            Assert.Null(await _tournamentService.EditAsync(model));
            Assert.Equal(new DateTime(2027, 3, 31), (await _context.Tournaments.FindAsync(1))!.EndDate);
        }

        [Fact]
        public async Task EditAsync_BlocksDatesThatLeaveMatchesOutside()
        {
            var model = new TournamentFormViewModel
            {
                Id = 1,
                Name = "Winter Split",
                Region = "Europe",
                StartDate = new DateTime(2027, 1, 20),
                EndDate = new DateTime(2027, 3, 20)
            };

            Assert.Equal("Some matches of this tournament would fall outside the new dates. Move those matches first.",
                await _tournamentService.EditAsync(model));
        }

        [Fact]
        public async Task EditAsync_RejectsUnknownTournamentAndInvalidForm()
        {
            var unknown = ValidForm();
            unknown.Id = 999;

            var duplicate = ValidForm();
            duplicate.Id = 1;
            duplicate.Name = "Spring Split";

            Assert.Equal("The tournament could not be found.", await _tournamentService.EditAsync(unknown));
            Assert.Equal("A tournament named Spring Split already exists.", await _tournamentService.EditAsync(duplicate));
        }

        [Fact]
        public async Task DeleteAsync_RemovesTournamentWithoutMatches()
        {
            _context.Tournaments.Add(new Tournament
            {
                Id = 10,
                Name = "Summer Split",
                Region = "Europe",
                StartDate = new DateTime(2027, 7, 1),
                EndDate = new DateTime(2027, 8, 31)
            });
            await _context.SaveChangesAsync();

            Assert.Null(await _tournamentService.DeleteAsync(10));
            Assert.Null(await _context.Tournaments.FindAsync(10));
        }

        [Fact]
        public async Task DeleteAsync_BlocksTournamentWithMatchesAndUnknownTournament()
        {
            Assert.Equal("Winter Split can't be deleted because it still has matches. Delete its matches first.",
                await _tournamentService.DeleteAsync(1));
            Assert.Equal("The tournament could not be found.", await _tournamentService.DeleteAsync(999));
        }
    }
}
