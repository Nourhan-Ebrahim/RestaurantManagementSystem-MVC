

using FastFood.DAL.Models.IdentityModule;
using FastFood.DAL.Models.Shared;

namespace FastFood.DAL.Models.OrderModule
{
    public class Order:BaseEntity
    {
        public string ApplicationUserId { get; set; }
        public virtual ApplicationUser ApplicationUser { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public decimal TotalPrice { get; set; }

        public OrderStatus Status { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; }
    }
}
