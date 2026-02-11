

using FastFood.DAL.Models.CartModule;
using FastFood.DAL.Models.OrderModule;
using Microsoft.AspNetCore.Identity;

namespace FastFood.DAL.Models.IdentityModule
{
    public class ApplicationUser:IdentityUser
    {
        public string FullName { get; set; }
        public string? ImageUrl { get; set; }

    
        public string? Address { get; set; }
        public string? City { get; set; }

        public virtual ICollection<CartItem> CartItems { get; set; } = new HashSet<CartItem>();


        public virtual ICollection<Order> Orders { get; set; } = new HashSet<Order>();
    }
}
