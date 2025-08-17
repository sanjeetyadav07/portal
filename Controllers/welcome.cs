using Microsoft.AspNetCore.Mvc;

namespace portal.Controllers
{
    public class welcome : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(IFormCollection obj)
        {
            int num1 = Convert.ToInt32(obj["txtnum1"]);
            int num2 = Convert.ToInt32(obj["txtnum2"]);
            int num3=num1 + num2;
            ViewBag.data = "Result is" + num3;
            return View();
        }
    }
}
