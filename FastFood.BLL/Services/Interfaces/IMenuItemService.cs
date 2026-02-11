

using FastFood.BLL.DTOS;

namespace FastFood.BLL.Services.Interfaces
{
    public interface IMenuItemService
    {
        public Task<IEnumerable<MenuItemDTO>> GetAll();
        public  Task<MenuItemDetailsDTO> GetById (int id);
    }
}
