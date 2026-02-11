

using FastFood.DAL.Models.MenuItemModule;
using FastFood.DAL.Models.Shared;

namespace FastFood.DAL.Models.OrderModule
{
    public class OrderItem :BaseEntity
    {
        public int MenuItemId { get; set; }
        public virtual MenuItem MenuItem { get; set; }

        public int OrderId { get; set; }
        public virtual Order Order { get; set; }

        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
