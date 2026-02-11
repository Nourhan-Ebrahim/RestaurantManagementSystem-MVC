using FastFood.BLL.Services.Interfaces;
using FastFood.PL.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FastFood.PL.Controllers
{
    public class MENUController : Controller
    {
        private readonly IMenuItemService _menuItemService;
        private readonly ICategoryService _categoryService;

        public MENUController(IMenuItemService menuItemService , ICategoryService categoryService)
        {
          _menuItemService = menuItemService;
           _categoryService = categoryService;
        }
        #region Index
        public async Task<IActionResult> Index()
        {

            var categories = await _categoryService.GetAll();
            var menuItems = await _menuItemService.GetAll();

            var viewModel = new MenuPageViewModel
            {
                Categories = categories,
                MenuItems = menuItems
            };

            return View(viewModel);

        }
        #endregion
        #region Details
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (!id.HasValue) return BadRequest();
            var MenuItem = await _menuItemService.GetById(id.Value);
            if (MenuItem == null) return NotFound();
            return View(MenuItem);
        }
        #endregion

    }
}
