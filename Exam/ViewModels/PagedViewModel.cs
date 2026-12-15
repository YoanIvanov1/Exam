namespace Exam.ViewModels
{
    public abstract class PagedViewModel
    {
        public int CurrentPage { get; set; } = 1;

        public int TotalPages { get; set; }

        public int TotalItems { get; set; }

        public bool HasPreviousPage => CurrentPage > 1;

        public bool HasNextPage => CurrentPage < TotalPages;

        // The search and filter values that every page link has to keep.
        public virtual IDictionary<string, string> GetRouteValues()
        {
            return new Dictionary<string, string>();
        }
    }
}
