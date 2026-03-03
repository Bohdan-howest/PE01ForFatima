using Microsoft.AspNetCore.Mvc;
using Wba.WebShop.Core.Repositories;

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
            var sweets = _sweetRepository.Sweets;
            return View(sweets);
        }

        public IActionResult Details(int id)
        {
            var sweet = _sweetRepository.Sweets.FirstOrDefault(s => s.Id == id);
            return View(sweet);
        }
    }
}