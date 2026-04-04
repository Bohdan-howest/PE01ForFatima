namespace Wba.WebShop_PE01.Web.ViewModels
{
    public class ManufacturerIndexViewModel
    {
        public ICollection<BaseViewModel> ManufacturerList { get; set; } = new List<BaseViewModel>();
    }
}