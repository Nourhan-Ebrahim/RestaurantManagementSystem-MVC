using FastFood.BLL.DTOS;
using FastFood.BLL.Services.Interfaces;
using FastFood.DAL.Data.Contexts;
using FastFood.DAL.Data.Repositories.Interfaces;
using FastFood.DAL.Models.CartModule;
using FastFood.DAL.Models.OrderModule;
using FastFood.DAL.Models.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;


namespace FastFood.BLL.Services.Classes
{
    public class CartService : ICartService
    {
      
        private readonly IUnitOfWork _unitOfWork;

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ApplicationDBContext _dbContext;

        public CartService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor,ApplicationDBContext dbContext)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
           _dbContext = dbContext;
        }
        public async Task AddToCart(int menuItemId)
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                throw new Exception("User must be logged in to add items to cart.");

            var existingCartItem = await _dbContext.CartItems
                .FirstOrDefaultAsync(ci => ci.UserId == userId && ci.MenuItemId == menuItemId);
            if (existingCartItem != null)
            {
                if (existingCartItem.IsDeleted)
                {
                    existingCartItem.Quantity = 1; 
                    existingCartItem.IsDeleted = false;
                }
                else
                {
                    existingCartItem.Quantity++; 
                }
            }
            else
            {
                var menuItem = await _dbContext.MenuItems.FindAsync(menuItemId);
                if (menuItem == null)
                    throw new Exception("Menu item not found.");

                var cartItem = new CartItem
                {
                    MenuItemId = menuItemId,
                    UserId = userId,
                    Quantity = 1,
                    IsDeleted = false
                };
                _dbContext.CartItems.Add(cartItem);
            }

            await _dbContext.SaveChangesAsync();

        }

        public async Task Checkout(string userId)
        {
            var cartItems = await _dbContext.CartItems
                .Where(ci => ci.UserId == userId && !ci.IsDeleted)
                .Include(ci => ci.MenuItem)
                .ToListAsync();

            if (!cartItems.Any()) return;

           
            var order = new Order
            {
               ApplicationUserId = userId,
                OrderDate = DateTime.Now,
                Status = OrderStatus.Pending,
                TotalPrice = cartItems.Sum(ci => ci.MenuItem.Price * ci.Quantity)
            };
            _dbContext.Orders.Add(order);

           
            foreach (var ci in cartItems)
            {
                var orderItem = new OrderItem
                {
                    Order = order,
                    MenuItemId = ci.MenuItemId,
                    Quantity = ci.Quantity,
                    Price = ci.MenuItem.Price
                };
                _dbContext.OrderItems.Add(orderItem);

                ci.IsDeleted = true;
            }

            await _dbContext.SaveChangesAsync();
        }


        public async Task DecreaseQuantity(int cartItemId)
        {
            var item = await _unitOfWork.CartItemRepository.GetById(cartItemId);
            if (item == null) return;

            if (item.Quantity > 1)
                item.Quantity--;
            else
                item.IsDeleted = true; // Soft delete

            await _unitOfWork.SaveChangesAsync();
        }


        public async Task<IEnumerable<CartItemDTO>> GetCartItems()
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return new List<CartItemDTO>();

            var cartItems = await _dbContext.CartItems
                .Include(ci => ci.MenuItem)
                .Where(ci => ci.UserId == userId && !ci.IsDeleted)
                .ToListAsync();

         
            return cartItems
                .Where(ci => ci.MenuItem != null)
                .Select(ci => new CartItemDTO
                {
                    Id = ci.Id,
                    MenuItemId = ci.MenuItemId,
                    Name = ci.MenuItem.Name,
                    ImageUrl = ci.MenuItem.ImageUrl,
                    Price = ci.MenuItem.Price,
                    Quantity = ci.Quantity
                })
                .ToList();
        }



        public async Task IncreaseQuantity(int cartItemId)
        {
            var item = await _unitOfWork.CartItemRepository.GetById(cartItemId);
            if (item == null) return;

            item.Quantity++;
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task RemoveItem(int cartItemId)
        {
            var item = await _unitOfWork.CartItemRepository.GetById(cartItemId);
            if (item == null) return;

            item.IsDeleted = true; // soft delete
            await _unitOfWork.SaveChangesAsync();


        }
    }
}
