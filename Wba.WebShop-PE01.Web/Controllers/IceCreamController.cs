using Microsoft.AspNetCore.Mvc;
using Wba.WebShop.Core.Repositories;
using Wba.WebShop_PE01.Web.ViewModels;

namespace Wba.WebShop_PE01.Web.Controllers
{
    public class IceCreamController : Controller
    {
        private readonly IceCreamRepository _iceCreamRepository;

        public IceCreamController()
        {
            _iceCreamRepository = new IceCreamRepository();    
        }

        public IActionResult Details(int id)
        {
            var iceCream = _iceCreamRepository.IceCreams.FirstOrDefault(i => i.Id == id);

            if (iceCream == null) return NotFound();

            var vm = new IceCreamDetailsViewModel
            {
                Id = id,
                Name = iceCream.Name,
                Flavor = iceCream.Flavor,
                Calories = iceCream.Calories,
                Price = iceCream.Price,
                IsAvailable = iceCream.IsAvailable,
                IceCreamImage = iceCream.IceCreamImage,
                ManufacturerNames = string.Join(", ", iceCream.Manufacturers.Select(m => m.Name))
            };

            return View(iceCream);
        }

        public IActionResult Index()
        {
            var vm = new IceCreamIndexViewModel
            {
                IceCreamList = _iceCreamRepository.IceCreams.Select(i => new IceCreamShowIceCreamViewModel
                {
                    Id = i.Id,
                    Name = i.Name,
                    Price = i.Price,
                    IceCreamImage = i.IceCreamImage
                }).ToList()
            };

            return View(vm);
        }
    }
}
