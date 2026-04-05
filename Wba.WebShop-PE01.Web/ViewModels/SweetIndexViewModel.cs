namespace Wba.WebShop_PE01.Web.ViewModels
{
    public class SweetIndexViewModel
    {
        public ICollection<SweetShowSweetViewModel> SweetList { get; set; } = new List<SweetShowSweetViewModel>();
    }
}