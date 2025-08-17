using Microsoft.AspNetCore.Mvc;
using portal.Models;

namespace portal.Controllers
{
    public class ScController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(simodel obj)
        {
            ViewBag.data = obj.p * obj.r * obj.t / 100;
            return View();
        }
    }
}
