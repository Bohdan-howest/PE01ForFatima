using Microsoft.AspNetCore.Mvc;
using Wba.WebShop.Core.Repositories;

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
            return View(iceCream);
        }

        public IActionResult Index()
        {
            var iceCreams = _iceCreamRepository.IceCreams;
            return View(iceCreams);
        }
    }
}
