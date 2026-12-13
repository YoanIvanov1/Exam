using System.ComponentModel.DataAnnotations;

namespace Exam.ViewModels
{
    public class TournamentFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter a tournament name.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "The name must be between {2} and {1} characters.")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Please enter a region.")]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "The region must be between {2} and {1} characters.")]
        public string Region { get; set; } = null!;

        [Required(ErrorMessage = "Please enter a start date.")]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }

        [Required(ErrorMessage = "Please enter an end date.")]
        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        public DateTime? EndDate { get; set; }
    }
}
