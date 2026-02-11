using FastFood.DAL.Data.Contexts;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FastFood.PL.Controllers
{
    public class ProfileController : Controller
    {
        private readonly ApplicationDBContext _dbContext;

        public ProfileController(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public IActionResult Index()
        {
            var userId = User.FindFirstValue( ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }
            var user= _dbContext.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return NotFound();


            return View(user);
        }
    }
}
