using Microsoft.AspNetCore.Mvc;
using Wba.WebShop.Core.Repositories;
using Wba.WebShop_PE01.Web.ViewModels;

namespace Wba.WebShop_PE01.Web.Controllers
{
    public class ManufacturerController : Controller
    {
        private readonly ManufacturerRepository _manufacturerRepository;

        public ManufacturerController()
        {
            _manufacturerRepository = new ManufacturerRepository();
        }

        public IActionResult Index()
        {
            var vm = new ManufacturerIndexViewModel
            {
                ManufacturerList = _manufacturerRepository.Manufacturers
                    .Select(m => new BaseViewModel
                    {
                        Id = m.Id,
                        BaseName = m.Name
                    }).ToList()
            };

            return View(vm);
        }

        public IActionResult Details(int id)
        {
            var manufacturer = _manufacturerRepository.Manufacturers.FirstOrDefault(m => m.Id == id);

            if (manufacturer == null) return NotFound();

            var vm = new ManufacturerDetailsViewModel
            {
                Id = manufacturer.Id,
                Name = manufacturer.Name,
                Country = manufacturer.Country
            };

            return View(vm);
        }
    }
}