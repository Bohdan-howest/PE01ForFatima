namespace Wba.WebShop_PE01.Web.ViewModels
{
    public class SearchResultsViewModel
    {
        public string Title { get; set; }
        public ICollection<SearchResultItemViewModel> Results { get; set; } = new List<SearchResultItemViewModel>();
    }
}