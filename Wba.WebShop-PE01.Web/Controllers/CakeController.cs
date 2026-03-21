using Microsoft.AspNetCore.Mvc;
using Wba.WebShop.Core.Repositories;
using Wba.WebShop_PE01.Web.ViewModels;

namespace Wba.WebShop_PE01.Web.Controllers
{
    public class CakeController : Controller
    {
        private readonly CakeRepository _cakeRepository;

        public CakeController()
        {
            _cakeRepository = new CakeRepository();    
        }

        public IActionResult Index()
        {
            var vm = new CakeIndexViewModel
            {
                CakeList = _cakeRepository.Cakes.Select(c => new CakeShowCakeViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Price = c.Price,
                    CakeImage = c.CakeImage,
                }).ToList()
            };
            return View(vm);
        }

        public IActionResult ShowCake(int cakeId)
        {
            var cake = _cakeRepository.Cakes.FirstOrDefault(c => c.Id == cakeId);

            if (cake == null) return NotFound();

            CakeShowCakeViewModel cakesShowCakeViewModel = new CakeShowCakeViewModel()
            {
                Id = cake.Id,
                Name = cake.Name,
                Price = cake.Price,
                CakeImage = cake.CakeImage,
            };

            return View(cakesShowCakeViewModel);
        }

        public IActionResult Details(int id)
        {
            var cake = _cakeRepository.GetCakeById(id);

            if (cake == null) return NotFound();

            var vm = new CakeDetailsViewModel
            {
                Id = cake.Id,
                Name = cake.Name,
                Flavor = cake.Flavor,
                Calories = cake.Calories,
                Weight = cake.Weight,
                Price = cake.Price,
                IsAvailable = cake.IsAvailable,
                CakeImage = cake.CakeImage,
                ManufacturerName = cake.Manufacturer?.Name
            };

            return View(vm);
        }
    }
}
