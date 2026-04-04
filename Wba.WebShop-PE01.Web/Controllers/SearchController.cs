using Microsoft.AspNetCore.Mvc;
using Wba.WebShop.Core.Repositories;
using Wba.WebShop_PE01.Web.ViewModels;

namespace Wba.WebShop_PE01.Web.Controllers
{
    public class SearchController : Controller
    {
        private readonly CakeRepository _cakeRepository;
        private readonly IceCreamRepository _iceCreamRepository;
        private readonly SweetRepository _sweetRepository;

        public SearchController()
        {
            _cakeRepository = new CakeRepository();
            _iceCreamRepository = new IceCreamRepository();
            _sweetRepository = new SweetRepository();
        }

        public IActionResult Index()
        {
            return View();
        }

        // 1. Cakes by flavor + max price
        public IActionResult CakesByFlavorAndPrice(string flavor, decimal maxPrice)
        {
            var vm = new SearchResultsViewModel
            {
                Title = $"Cakes with flavor '{flavor}' and price lower than €{maxPrice}",
                Results = _cakeRepository.Cakes
                    .Where(c => c.Flavor.ToLower().Contains(flavor.ToLower()) && c.Price < maxPrice)
                    .Select(c => new SearchResultItemViewModel
                    {
                        Name = c.Name,
                        CategoryName = "Cake",
                        Price = c.Price,
                        IsAvailable = c.IsAvailable
                    }).ToList()
            };

            return View("Results", vm);
        }

        // 2. Available ice creams by max price
        public IActionResult AvailableIceCreamsByPrice(bool available, decimal maxPrice)
        {
            var vm = new SearchResultsViewModel
            {
                Title = $"IceCreams available = {available} and price lower than €{maxPrice}",
                Results = _iceCreamRepository.IceCreams
                    .Where(i => i.IsAvailable == available && i.Price < maxPrice)
                    .Select(i => new SearchResultItemViewModel
                    {
                        Name = i.Name,
                        CategoryName = "IceCream",
                        Price = i.Price,
                        IsAvailable = i.IsAvailable
                    }).ToList()
            };

            return View("Results", vm);
        }

        // 3. Sweets by manufacturer + availability
        public IActionResult SweetsByManufacturerAndAvailability(string manufacturer, bool available)
        {
            var vm = new SearchResultsViewModel
            {
                Title = $"Sweets by manufacturer '{manufacturer}' and available = {available}",
                Results = _sweetRepository.Sweets
                    .Where(s => s.Manufacturer.Name.ToLower().Contains(manufacturer.ToLower()) && s.IsAvailable == available)
                    .Select(s => new SearchResultItemViewModel
                    {
                        Name = s.Name,
                        CategoryName = "Sweet",
                        Price = s.Price,
                        IsAvailable = s.IsAvailable
                    }).ToList()
            };

            return View("Results", vm);
        }
    }
}