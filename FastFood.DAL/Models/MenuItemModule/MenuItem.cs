

using FastFood.DAL.Models.CategoryModule;
using FastFood.DAL.Models.Shared;

namespace FastFood.DAL.Models.MenuItemModule
{
    public class MenuItem :BaseEntity
    {
   
        public decimal Price { get; set; }
    
        public string ImageUrl { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; } = null!;
    }
}
