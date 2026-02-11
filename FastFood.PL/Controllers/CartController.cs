using FastFood.BLL.DTOS;
using FastFood.BLL.Services.Classes;
using FastFood.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace FastFood.PL.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
           _cartService = cartService;
        }
        public async Task<IActionResult> Index()
        {
           var items= await _cartService.GetCartItems();
            return View(items);
        }
        [HttpPost]
        public async Task<IActionResult> AddToCart(int menuItemId)
        {
            try
            {
                await _cartService.AddToCart(menuItemId);
                return Json(new { success = true, message = "Item Added To Cart !" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> IncreaseQuantity(int cartItemId)
        {
            await _cartService.IncreaseQuantity(cartItemId);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> DecreaseQuantity(int cartItemId)
        {
            await _cartService.DecreaseQuantity(cartItemId);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> RemoveItem(int cartItemId)
        {
            await _cartService.RemoveItem(cartItemId);
            return RedirectToAction("Index");
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Checkout()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _cartService.Checkout(userId);

            TempData["OrderMessage"] = "Order placed successfully!";
            return RedirectToAction("MyOrders", "Order");
        }





    }
}
