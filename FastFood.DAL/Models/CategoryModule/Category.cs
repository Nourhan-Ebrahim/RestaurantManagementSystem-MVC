

using FastFood.DAL.Models.MenuItemModule;
using FastFood.DAL.Models.Shared;

namespace FastFood.DAL.Models.CategoryModule
{
    public class Category :BaseEntity
    {

        public virtual ICollection<MenuItem> MenuItems { get; set; }=new HashSet<MenuItem>();
    }
}
