namespace Exam.ViewModels
{
    public class TournamentViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Region { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int MatchesCount { get; set; }
    }
}
