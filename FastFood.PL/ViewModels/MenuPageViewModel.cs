using FastFood.BLL.DTOS;

namespace FastFood.PL.ViewModels
{
    public class MenuPageViewModel
    {
        public IEnumerable<CategoryDTO> Categories { get; set; }
        public IEnumerable<MenuItemDTO> MenuItems { get; set; }
    }
}
