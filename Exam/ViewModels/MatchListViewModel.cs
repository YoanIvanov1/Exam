using Microsoft.AspNetCore.Mvc.Rendering;

namespace Exam.ViewModels
{
    public class MatchListViewModel : PagedViewModel
    {
        public const int PageSize = 5;

        public string? SearchTerm { get; set; }

        public int? TournamentId { get; set; }

        public IEnumerable<MatchViewModel> Matches { get; set; } = new List<MatchViewModel>();

        public IEnumerable<SelectListItem> Tournaments { get; set; } = new List<SelectListItem>();

        public override IDictionary<string, string> GetRouteValues()
        {
            var values = base.GetRouteValues();

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                values["searchTerm"] = SearchTerm;
            }

            if (TournamentId != null)
            {
                values["tournamentId"] = TournamentId.Value.ToString();
            }

            return values;
        }
    }
}
