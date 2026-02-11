using FastFood.DAL.Models.CartModule;
using FastFood.DAL.Models.CategoryModule;
using FastFood.DAL.Models.IdentityModule;
using FastFood.DAL.Models.MenuItemModule;
using FastFood.DAL.Models.OrderModule;
using FastFood.DAL.Models.ReservationModule;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FastFood.DAL.Data.Contexts
{
    public class ApplicationDBContext(DbContextOptions <ApplicationDBContext> options) :IdentityDbContext<ApplicationUser>(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); 

            // Config MenuItem
            modelBuilder.Entity<MenuItem>().Property(c => c.Name).HasMaxLength(50).IsRequired();
            modelBuilder.Entity<MenuItem>()
                .Property(m => m.Price)
                .HasColumnType("decimal(18,2)");

            // Config Category
            modelBuilder.Entity<Category>().Property(m => m.Name).HasMaxLength(100).IsRequired();

            // Relationships
            modelBuilder.Entity<Category>()
                .HasMany(c => c.MenuItems)
                .WithOne(m => m.Category)
                .HasForeignKey(m => m.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CartItem>()
                .HasOne(c => c.MenuItem)
                .WithMany()
                .HasForeignKey(c => c.MenuItemId);

            modelBuilder.Entity<CartItem>()
                .HasIndex(c => new { c.UserId, c.MenuItemId })
                .IsUnique();

            modelBuilder.Entity<Order>()
                .HasMany(o => o.OrderItems)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.MenuItem)
                .WithMany()
                .HasForeignKey(oi => oi.MenuItemId);

            modelBuilder.Entity<TableReservation>()
                .Property(r => r.Status)
                .HasConversion<string>();
           

            // Categories
            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Burger", Description = "Delicious Burgers" },
                new Category { Id = 2, Name = "Pizza", Description = "Cheesy Pizzas" },
                new Category { Id = 3, Name = "Pasta", Description = "Tasty Pasta Dishes" },
                new Category { Id = 4, Name = "Fries", Description = "Tasty Fries" }
            );

            // Seed MenuItems
            modelBuilder.Entity<MenuItem>().HasData(
                new MenuItem
                {
                    Id = 1,
                    Name = "Classic Burger",
                    Description = "Veniam debitis quaerat officiis quasi cupiditate quo, quisquam velit, magnam voluptatem repellendus sed eaque",
                    Price = 30.00m,
                    IsDeleted = false,
                    ImageUrl = "/images/f2.png",
                    CategoryId = 1
                },
                new MenuItem
                {
                    Id = 2,
                    Name = "Cheese Burger",
                    Description = "Veniam debitis quaerat officiis quasi cupiditate quo, quisquam velit, magnam voluptatem repellendus sed eaque",
                    Price = 35.00m,
                    IsDeleted = false,
                    ImageUrl = "/images/f2.png",
                    CategoryId = 1
                },
                new MenuItem
                {
                    Id = 3,
                    Name = "Margherita Pizza",
                    Description = "Veniam debitis quaerat officiis quasi cupiditate quo, quisquam velit, magnam voluptatem repellendus sed eaque",
                    Price = 25.50m,
                    IsDeleted = false,
                    ImageUrl = "/images/f1.png",
                    CategoryId = 2
                },
                new MenuItem
                {
                    Id = 4,
                    Name = "Pepperoni Pizza",
                    Description = "Veniam debitis quaerat officiis quasi cupiditate quo, quisquam velit, magnam voluptatem repellendus sed eaque",
                    Price = 45.00m,
                    IsDeleted = false,
                    ImageUrl = "/images/f3.png",
                    CategoryId = 2
                },
                new MenuItem
                {
                    Id = 5,
                    Name = "Spaghetti Bolognese",
                    Description = "Veniam debitis quaerat officiis quasi cupiditate quo, quisquam velit, magnam voluptatem repellendus sed eaque",
                    Price = 35.00m,
                    IsDeleted = false,
                    ImageUrl = "/images/f4.png",
                    CategoryId = 3
                },
                new MenuItem
                {
                    Id = 6,
                    Name = "Fettuccine Alfredo",
                    Description = "Creamy pasta with parmesan cheese.",
                    Price = 40.00m,
                    IsDeleted = false,
                    ImageUrl = "/images/f9.png",
                    CategoryId = 3
                },
                new MenuItem
                {
                    Id = 7,
                    Name = "French Fries",
                    Description = "Veniam debitis quaerat officiis quasi cupiditate quo, quisquam velit, magnam voluptatem repellendus sed eaque",
                    Price = 20.00m,
                    IsDeleted = false,
                    ImageUrl = "/images/f5.png",
                    CategoryId = 4
                },
                new MenuItem
                {
                    Id = 8,
                    Name = "Cheese Fries",
                    Description = "Veniam debitis quaerat officiis quasi cupiditate quo, quisquam velit, magnam voluptatem repellendus sed eaque",
                    Price = 25.00m,
                    IsDeleted = false,
                    ImageUrl = "/images/f6.png",
                    CategoryId = 4
                }
            );
        }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<TableReservation> TableReservations { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
    }
}
        

     
