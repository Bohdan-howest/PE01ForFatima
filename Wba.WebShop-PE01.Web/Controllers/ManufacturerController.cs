using Microsoft.AspNetCore.Mvc;
using Wba.WebShop.Core.Entities;
using Wba.WebShop.Core.Repositories;

namespace Wba.WebShop_PE01.Web.Controllers
{
    public class ManufacturerController : Controller
    {
        private readonly ManufacturerRepository _manufacturerRepository;

        public ManufacturerController()
        {
            _manufacturerRepository = new ManufacturerRepository();
        }

        public IActionResult Details(int id)
        {
            var manufacturers = _manufacturerRepository.Manufacturers.FirstOrDefault(m => m.Id == id);
            return View(manufacturers);
        }

        public IActionResult Index()
        {
            var manufacturer = _manufacturerRepository.Manufacturers;
            return View(manufacturer);
        }
    }
}