using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Exam.ViewModels
{
    public class MatchFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please choose the first team.")]
        [Display(Name = "Team A")]
        public int? TeamAId { get; set; }

        [Required(ErrorMessage = "Please choose the second team.")]
        [Display(Name = "Team B")]
        public int? TeamBId { get; set; }

        [Required(ErrorMessage = "Please choose a tournament.")]
        [Display(Name = "Tournament")]
        public int? TournamentId { get; set; }

        [Required(ErrorMessage = "Please enter a date.")]
        [DataType(DataType.Date)]
        public DateTime? Date { get; set; }

        [Required(ErrorMessage = "Please enter a location.")]
        [StringLength(50, ErrorMessage = "The location must be at most {1} characters.")]
        public string Location { get; set; } = null!;

        public IEnumerable<SelectListItem> Teams { get; set; } = new List<SelectListItem>();

        public IEnumerable<SelectListItem> Tournaments { get; set; } = new List<SelectListItem>();
    }
}
