using System.ComponentModel.DataAnnotations;

namespace Exam.ViewModels
{
    public class MatchResultViewModel
    {
        public int MatchId { get; set; }

        public int TeamAId { get; set; }

        public string TeamA { get; set; } = null!;

        public int TeamBId { get; set; }

        public string TeamB { get; set; } = null!;

        [Required(ErrorMessage = "Please choose the winning team.")]
        [Display(Name = "Winner")]
        public int? WinnerTeamId { get; set; }
    }
}
