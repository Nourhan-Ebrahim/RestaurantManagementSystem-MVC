using FastFood.DAL.Data.Contexts;
using FastFood.DAL.Data.Repositories.Interfaces;
using FastFood.DAL.Models.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.DAL.Data.Repositories.Classes
{
    public class GenericRepository<TEntity>(ApplicationDBContext _dbContext) : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        public  async Task Add(TEntity entity)
        {

          await _dbContext.Set<TEntity>().AddAsync(entity);


        }

        public async Task<int> Delete(int id)
        {
          var entity=await  _dbContext.Set<TEntity>().FindAsync(id);
            if (entity == null) return 0;
            entity.IsDeleted = true;
            _dbContext.Set<TEntity>().Update(entity);
            return await _dbContext.SaveChangesAsync();
        }

        public  async Task<IEnumerable<TEntity>> GetAll()
        {
            var result =  await _dbContext.Set<TEntity>().Where(entity=>entity.IsDeleted==false).ToListAsync();
            return result;
       
        }

        public async Task<TEntity> GetById(int id)
        {
           return await _dbContext.Set<TEntity>().FindAsync(id);
        }

        public async Task<int> Update(TEntity entity)
        {

             _dbContext.Set<TEntity>().Update(entity);
            return await _dbContext.SaveChangesAsync();
            
        }
    }
}
