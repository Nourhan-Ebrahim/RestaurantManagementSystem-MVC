

using FastFood.DAL.Models.Shared;

namespace FastFood.DAL.Data.Repositories.Interfaces
{
    public interface IGenericRepository <TEntity> where TEntity : BaseEntity
    {
        public Task<IEnumerable<TEntity>> GetAll();
        public Task<TEntity> GetById (int id);
        public Task Add(TEntity entity);
        public Task<int> Update(TEntity entity);
        public Task<int> Delete(int id);
    }
}
