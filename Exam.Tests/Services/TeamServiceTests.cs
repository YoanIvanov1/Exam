using Exam.Data;
using Exam.Models;
using Exam.Services;
using Exam.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Exam.Tests.Services
{
    public class TeamServiceTests
    {
        private readonly ApplicationDbContext _context;
        private readonly TeamService _teamService;

        public TeamServiceTests()
        {
            _context = TestDbContextFactory.Create();
            _teamService = new TeamService(_context);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsTeamsOrderedByRanking()
        {
            var teams = (await _teamService.GetAllAsync()).ToList();

            Assert.Equal(4, teams.Count);
            Assert.Equal(new[] { 1, 2, 3, 4 }, teams.Select(t => t.Ranking));
        }

        [Fact]
        public async Task GetByIdAsync_And_GetEditFormAsync_ReturnTeamOrNull()
        {
            Assert.Equal("G2", (await _teamService.GetByIdAsync(2))!.Name);
            Assert.Equal("G2", (await _teamService.GetEditFormAsync(2))!.Name);
            Assert.Null(await _teamService.GetByIdAsync(999));
            Assert.Null(await _teamService.GetEditFormAsync(999));
        }

        [Fact]
        public async Task CreateAsync_AddsTeamWithTrimmedValues()
        {
            var model = new TeamFormViewModel { Name = "  FNC ", Region = " Europe ", Ranking = 5 };

            var error = await _teamService.CreateAsync(model);

            Assert.Null(error);
            var team = await _context.Teams.SingleAsync(t => t.Ranking == 5);
            Assert.Equal("FNC", team.Name);
            Assert.Equal("Europe", team.Region);
        }

        [Fact]
        public async Task CreateAsync_RejectsDuplicateName()
        {
            var model = new TeamFormViewModel { Name = " LR ", Region = "Europe", Ranking = 5 };

            Assert.Equal("A team named LR already exists.", await _teamService.CreateAsync(model));
            Assert.Equal(4, await _context.Teams.CountAsync());
        }

        [Fact]
        public async Task EditAsync_UpdatesTeamAndAllowsKeepingItsOwnName()
        {
            var model = new TeamFormViewModel { Id = 1, Name = "LR", Region = "Europe West", Ranking = 2 };

            var error = await _teamService.EditAsync(model);

            Assert.Null(error);
            Assert.Equal("Europe West", (await _context.Teams.FindAsync(1))!.Region);
        }

        [Fact]
        public async Task EditAsync_RejectsUnknownTeamAndNameOfAnotherTeam()
        {
            Assert.Equal("The team could not be found.",
                await _teamService.EditAsync(new TeamFormViewModel { Id = 999, Name = "X", Region = "Y", Ranking = 1 }));
            Assert.Equal("A team named G2 already exists.",
                await _teamService.EditAsync(new TeamFormViewModel { Id = 1, Name = "G2", Region = "Europe", Ranking = 1 }));
        }

        [Fact]
        public async Task DeleteAsync_RemovesTeamWithoutMatches()
        {
            _context.Teams.Add(new Team { Id = 10, Name = "FNC", Region = "Europe", Ranking = 5 });
            await _context.SaveChangesAsync();

            Assert.Null(await _teamService.DeleteAsync(10));
            Assert.Null(await _context.Teams.FindAsync(10));
        }

        [Fact]
        public async Task DeleteAsync_BlocksTeamWithMatchesAndUnknownTeam()
        {
            Assert.Equal("LR can't be deleted because it still has matches. Delete its matches first.",
                await _teamService.DeleteAsync(1));
            Assert.Equal("The team could not be found.", await _teamService.DeleteAsync(999));
        }
    }
}
