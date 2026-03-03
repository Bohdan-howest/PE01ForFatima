using Microsoft.AspNetCore.Mvc;
using Wba.WebShop.Core.Repositories;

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
            var cakes = _cakeRepository.Cakes;
            return View();
        }

        public IActionResult Details(int id)
        {
            var cake = _cakeRepository.Cakes.FirstOrDefault(c => c.Id == id);
            return View(cake);
        }
    }
}
