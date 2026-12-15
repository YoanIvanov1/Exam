using System.ComponentModel.DataAnnotations;

namespace Exam.Models
{
    public class Match
    {
        public int Id { get; set; }

        [Required]
        public int TeamAId { get; set; }

        public Team TeamA { get; set; } = null!;

        [Required]
        public int TeamBId { get; set; }

        public Team TeamB { get; set; } = null!;

        [Required]
        public int TournamentId { get; set; }

        public Tournament Tournament { get; set; } = null!;

        public int? WinnerTeamId { get; set; }

        public Team? WinnerTeam { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [StringLength(50)]
        public string Location { get; set; } = null!;

        public ICollection<Bet> Bets { get; set; } = new List<Bet>();
    }
}
