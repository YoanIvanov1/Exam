using Exam.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Exam.Data.Configurations
{
    public class TournamentConfiguration : IEntityTypeConfiguration<Tournament>
    {
        public void Configure(EntityTypeBuilder<Tournament> builder)
        {
            builder.HasData(
                new Tournament { Id = 1, Name = "Winter Split", Region = "Europe", StartDate = new DateTime(2027, 1, 10), EndDate = new DateTime(2027, 3, 20), PrizePool = 200000 },
                new Tournament { Id = 2, Name = "Spring Split", Region = "Europe", StartDate = new DateTime(2027, 4, 5), EndDate = new DateTime(2027, 6, 15), PrizePool = 250000 }
            );
        }
    }
}
