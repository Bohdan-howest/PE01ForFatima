using Microsoft.AspNetCore.Mvc;
using Wba.WebShop.Core.Repositories;
using Wba.WebShop_PE01.Web.ViewModels;

namespace Wba.WebShop_PE01.Web.Controllers
{
    public class SweetController : Controller
    {
        private readonly SweetRepository _sweetRepository;

        public SweetController()
        {
            _sweetRepository = new SweetRepository();
        }

        public IActionResult Index()
        {
            var vm = new SweetIndexViewModel
            {
                SweetList = _sweetRepository.Sweets.Select(s => new SweetShowSweetViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    Price = s.Price,
                    SweetImage = s.SweetImage
                }).ToList()
            };

            return View(vm);
        }

        public IActionResult Details(int id)
        {
            var sweet = _sweetRepository.GetSweetById(id);

            if (sweet == null)
            {
                return NotFound();
            }

            var vm = new SweetDetailsViewModel
            {
                Id = sweet.Id,
                Name = sweet.Name,
                Flavor = sweet.Flavor,
                Price = sweet.Price,
                IsAvailable = sweet.IsAvailable,
                SweetImage = sweet.SweetImage,
                ManufacturerName = sweet.Manufacturer?.Name
            };

            return View(vm);
        }
    }
}