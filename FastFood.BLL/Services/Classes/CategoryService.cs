using FastFood.BLL.DTOS;
using FastFood.BLL.Services.Interfaces;
using FastFood.DAL.Data.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Services.Classes
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(IUnitOfWork unitOfWork)
        {
           _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<CategoryDTO>> GetAll()
        {
            var items = await _unitOfWork.CategoryRepository.GetAll();
            var itemsDTO = items.Select(item => new CategoryDTO()
            {
                Id = item.Id,
                Name = item.Name,
                

            }).ToList();
            return itemsDTO;
        }
    }
}
