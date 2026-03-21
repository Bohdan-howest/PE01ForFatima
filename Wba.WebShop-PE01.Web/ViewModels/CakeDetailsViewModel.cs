namespace Wba.WebShop_PE01.Web.ViewModels
{
    public class CakeDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Flavor { get; set; }
        public int Calories { get; set; }
        public int Weight { get; set; }
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
        public string CakeImage { get; set; }
        public string ManufacturerName { get; set; }
    }
}