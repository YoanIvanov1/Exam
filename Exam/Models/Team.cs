using System.ComponentModel.DataAnnotations;

namespace Exam.Models
{
    public class Team
    {
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string Name { get; set; } = null!;

        [Required]
        [StringLength(20)]
        public string Region { get; set; } = null!;

        [Range(1, 12)]
        public int Ranking { get; set; }

        public ICollection<Match> MatchesAsTeamA { get; set; } = new List<Match>();

        public ICollection<Match> MatchesAsTeamB { get; set; } = new List<Match>();
    }
}
