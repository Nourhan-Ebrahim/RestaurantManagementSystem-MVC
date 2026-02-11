using FastFood.BLL.DTOS;
using FastFood.DAL.Models.CartModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Services.Interfaces
{
    public interface ICartService
    {
        public Task AddToCart(int menuItemId);
        public Task<IEnumerable<CartItemDTO>> GetCartItems();
        Task IncreaseQuantity(int cartItemId);
        Task DecreaseQuantity(int cartItemId);
        Task RemoveItem(int cartItemId);
        Task Checkout(string userId);

    }
}
