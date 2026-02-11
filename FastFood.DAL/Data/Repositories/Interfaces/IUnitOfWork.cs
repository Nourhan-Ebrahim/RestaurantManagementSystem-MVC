

using FastFood.DAL.Models.CartModule;
using FastFood.DAL.Models.CategoryModule;
using FastFood.DAL.Models.MenuItemModule;
using FastFood.DAL.Models.ReservationModule;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace FastFood.DAL.Data.Repositories.Interfaces
{
    public interface IUnitOfWork 
    {
        public IGenericRepository<MenuItem> MenuRepository { get; }
        public IGenericRepository <Category> CategoryRepository { get; }
        public IGenericRepository<TableReservation> ReservationRepository { get; }
        public IGenericRepository<CartItem> CartItemRepository { get; }
        Task<int> SaveChangesAsync();
    }
}
