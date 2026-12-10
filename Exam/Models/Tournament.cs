using System.ComponentModel.DataAnnotations;

namespace Exam.Models
{
    public class Tournament
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = null!;

        [Required]
        [StringLength(20)]
        public string Region { get; set; } = null!;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Range(0, 10000000)]
        public int PrizePool { get; set; }

        public ICollection<Match> Matches { get; set; } = new List<Match>();
    }
}
