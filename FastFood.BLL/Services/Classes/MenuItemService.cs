

using FastFood.BLL.DTOS;
using FastFood.BLL.Services.Interfaces;
using FastFood.DAL.Data.Repositories.Interfaces;

namespace FastFood.BLL.Services.Classes
{
    public class MenuItemService(IUnitOfWork _unitOfWork) : IMenuItemService
    {
        public async Task<IEnumerable<MenuItemDTO>> GetAll()
        {
            var items= await _unitOfWork.MenuRepository.GetAll();
            var itemsDTO = items.Select(item => new MenuItemDTO()
            {
                Id = item.Id,
                Name = item.Name,
                Description= item.Description,
                Price = item.Price,
               ImageUrl = item.ImageUrl,
               CategoryName=item.Category.Name,
               CategoryId=item.CategoryId

            }).ToList();
            return itemsDTO;
        
        }

        public async Task<MenuItemDetailsDTO> GetById(int id)
        {
            var item= await _unitOfWork.MenuRepository.GetById(id);
            var itemDTO=new MenuItemDetailsDTO()
            {
                Id = item.Id,
                Name = item.Name,
                Description= item.Description,
                Price = item.Price,
                ImageUrl = item.ImageUrl,
                CategoryName=item.Category.Name,
                CategoryId=item.CategoryId
            };
            return itemDTO;
        }
    }
}
