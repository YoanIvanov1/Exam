using Exam.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Exam.Data.Configurations
{
    public class MatchConfiguration : IEntityTypeConfiguration<Match>
    {
        public void Configure(EntityTypeBuilder<Match> builder)
        {
            builder.HasOne(m => m.TeamA)
                .WithMany(t => t.MatchesAsTeamA)
                .HasForeignKey(m => m.TeamAId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.TeamB)
                .WithMany(t => t.MatchesAsTeamB)
                .HasForeignKey(m => m.TeamBId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.WinnerTeam)
                .WithMany()
                .HasForeignKey(m => m.WinnerTeamId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.Tournament)
                .WithMany(t => t.Matches)
                .HasForeignKey(m => m.TournamentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new Match { Id = 1, TeamAId = 1, TeamBId = 2, TournamentId = 1, Date = new DateTime(2027, 1, 15), Location = "Stadium A" },
                new Match { Id = 2, TeamAId = 4, TeamBId = 3, TournamentId = 1, Date = new DateTime(2027, 1, 16), Location = "Stadium B" },
                new Match { Id = 3, TeamAId = 1, TeamBId = 4, TournamentId = 1, Date = new DateTime(2027, 1, 22), Location = "Stadium C" },
                new Match { Id = 4, TeamAId = 2, TeamBId = 3, TournamentId = 1, Date = new DateTime(2027, 1, 23), Location = "Stadium D" },
                new Match { Id = 5, TeamAId = 1, TeamBId = 3, TournamentId = 2, Date = new DateTime(2027, 4, 10), Location = "Stadium A" },
                new Match { Id = 6, TeamAId = 2, TeamBId = 4, TournamentId = 2, Date = new DateTime(2027, 4, 11), Location = "Stadium B" },
                new Match { Id = 7, TeamAId = 3, TeamBId = 4, TournamentId = 2, Date = new DateTime(2027, 4, 17), Location = "Stadium C" },
                new Match { Id = 8, TeamAId = 1, TeamBId = 2, TournamentId = 2, Date = new DateTime(2027, 4, 18), Location = "Stadium D" }
            );
        }
    }
}
