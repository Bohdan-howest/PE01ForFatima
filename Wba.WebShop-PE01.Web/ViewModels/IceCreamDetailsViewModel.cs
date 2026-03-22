namespace Wba.WebShop_PE01.Web.ViewModels
{
    public class IceCreamDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Flavor { get; set; }
        public int Calories { get; set; }
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
        public string IceCreamImage { get; set; }
        public string ManufacturerNames { get; set; }
    }
}