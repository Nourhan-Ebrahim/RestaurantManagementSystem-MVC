

using FastFood.DAL.Models.MenuItemModule;
using FastFood.DAL.Models.Shared;

namespace FastFood.DAL.Models.CartModule
{
    public class CartItem:BaseEntity
    {
        

        public int MenuItemId { get; set; } 
        public string UserId { get; set; } 

        public int Quantity { get; set; } 

      
        public virtual MenuItem MenuItem { get; set; }
    }
}
