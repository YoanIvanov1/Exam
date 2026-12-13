using System.ComponentModel.DataAnnotations;

namespace Exam.ViewModels
{
    public class TeamFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter a team name.")]
        [StringLength(10, MinimumLength = 2, ErrorMessage = "The name must be between {2} and {1} characters.")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Please enter a region.")]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "The region must be between {2} and {1} characters.")]
        public string Region { get; set; } = null!;

        [Required(ErrorMessage = "Please enter a ranking.")]
        [Range(1, 12, ErrorMessage = "The ranking must be between {1} and {2}.")]
        public int? Ranking { get; set; }
    }
}
