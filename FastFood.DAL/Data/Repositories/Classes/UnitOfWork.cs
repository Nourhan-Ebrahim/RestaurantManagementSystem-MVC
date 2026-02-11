

using FastFood.DAL.Data.Contexts;
using FastFood.DAL.Data.Repositories.Interfaces;
using FastFood.DAL.Models.CartModule;
using FastFood.DAL.Models.CategoryModule;
using FastFood.DAL.Models.MenuItemModule;
using FastFood.DAL.Models.ReservationModule;

namespace FastFood.DAL.Data.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly Lazy<IGenericRepository<Category>> _catgoryRepository;
        private readonly Lazy<IGenericRepository<MenuItem>> _menuRepository;
        private readonly Lazy<IGenericRepository<TableReservation>> _reservationRepository;
        private readonly Lazy <IGenericRepository<CartItem>> _cartRepository;   

        public UnitOfWork(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
            _catgoryRepository = new Lazy<IGenericRepository<Category>>(() => new GenericRepository<Category>(_dbContext));
            _menuRepository= new Lazy<IGenericRepository<MenuItem>>(()=>new GenericRepository<MenuItem>(_dbContext));
            _reservationRepository= new Lazy<IGenericRepository<TableReservation>>(() => new GenericRepository<TableReservation>(_dbContext));
            _cartRepository= new Lazy<IGenericRepository<CartItem>>(() => new GenericRepository<CartItem>(_dbContext));
        }
        public IGenericRepository<MenuItem> MenuRepository => _menuRepository.Value;

        public IGenericRepository<Category> CategoryRepository => _catgoryRepository.Value;

        public IGenericRepository<TableReservation> ReservationRepository => _reservationRepository.Value;

        public IGenericRepository<CartItem> CartItemRepository => _cartRepository.Value;

        public Task<int> SaveChangesAsync()
        {
            return _dbContext.SaveChangesAsync();
        }
    }
}
