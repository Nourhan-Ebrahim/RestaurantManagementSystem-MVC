using FastFood.BLL.DTOS;
using FastFood.BLL.Services.Interfaces;
using FastFood.DAL.Models.IdentityModule;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FastFood.PL.Controllers
{
    public class OrderController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IOrderService _orderService;

        public OrderController(UserManager<ApplicationUser> userManager,IOrderService orderService)
        {
            _userManager = userManager;
          _orderService = orderService;
        }
        [Authorize]
        public async Task<IActionResult> MyOrders()
        {
            var userId = _userManager.GetUserId(User);
            var orders = await _orderService.GetOrdersByUserId(userId);

            if (orders == null) orders = new List<OrderDTO>(); 
            return View(orders);
        }

    }
}
