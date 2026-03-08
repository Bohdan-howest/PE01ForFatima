namespace Wba.WebShop_PE01.Web.ViewModels
{
    public class CakeIndexViewModel
    {
        public ICollection<CakeShowCakeViewModel> CakeList { get; set; } = new List<CakeShowCakeViewModel>();
    }
}