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
                CakeList = _cakeRepository.Cakes.Select(c => new BaseViewModel
                {
                    Id = c.Id,
                    BaseName = c.Name,
                }).ToList()
            };
            return View(vm);
        }

        public IActionResult Details(int id)
        {
            var cake = _cakeRepository.Cakes.FirstOrDefault(c => c.Id == id);
            return View(cake);
        }
    }
}
