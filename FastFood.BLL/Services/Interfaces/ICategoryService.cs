

using FastFood.BLL.DTOS;

namespace FastFood.BLL.Services.Interfaces
{
    public interface ICategoryService
    {
        public Task<IEnumerable<CategoryDTO>> GetAll();
    }
}
