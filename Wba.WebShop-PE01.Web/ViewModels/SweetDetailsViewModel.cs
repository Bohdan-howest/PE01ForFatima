namespace Wba.WebShop_PE01.Web.ViewModels
{
    public class SweetDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Flavor { get; set; }
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
        public string SweetImage { get; set; }
        public string ManufacturerName { get; set; }
    }
}