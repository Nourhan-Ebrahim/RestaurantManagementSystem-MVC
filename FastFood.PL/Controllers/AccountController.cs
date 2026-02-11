using FastFood.DAL.Models.IdentityModule;
using FastFood.PL.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FastFood.PL.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser> userManager,SignInManager<ApplicationUser> signInManager)
        {
           _userManager = userManager;
            _signInManager = signInManager;
        }
        #region Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel registerViewModel)
        {
            //server side validation
            if (!ModelState.IsValid) return View(registerViewModel);
            var user = new ApplicationUser()
            {
                UserName=registerViewModel.Email,
                Email=registerViewModel.Email,
                PhoneNumber=registerViewModel.PhoneNumber,
                FullName=registerViewModel.FullName,
                City=registerViewModel.City,
                Address=registerViewModel.Address

            };
         var result=  await _userManager.CreateAsync(user,registerViewModel.Password);
            if (result.Succeeded) return RedirectToAction("Login");
            else 
               foreach(var item in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, item.Description);
                }
            return View(registerViewModel);
        }
        #endregion
        #region Login
        public IActionResult Login ()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginViewModel)
        {
            if (!ModelState.IsValid) return View(loginViewModel);
            var user = await _userManager.FindByEmailAsync(loginViewModel.Email);
            if (user is not null)
            {
                var flag = await _userManager.CheckPasswordAsync(user, loginViewModel.Password);
                if (flag)
                {
                    //login
                    var result = await _signInManager.PasswordSignInAsync(user, loginViewModel.Password, loginViewModel.RememberMe, false);
                    if (result.IsNotAllowed)
                        ModelState.AddModelError(string.Empty, "Your Account is Not Allowed");
                    if (result.IsLockedOut)
                        ModelState.AddModelError(string.Empty, "Your Account is LocedOut");
                    if (result.Succeeded)
                        return RedirectToAction(nameof(HomeController.Index), "Home");
                }

            }
            ModelState.AddModelError(string.Empty, "Your Account is Not Valid");
            return View(loginViewModel);
        }
        #endregion
        #region LogOut
        public IActionResult Logout()
        {
            _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
      
        }
        #endregion
    }
}
