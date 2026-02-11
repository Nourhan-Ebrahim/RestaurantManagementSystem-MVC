using Microsoft.AspNetCore.Mvc;

namespace FastFood.PL.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult About()
        {
            return View();
        }
    }
}
