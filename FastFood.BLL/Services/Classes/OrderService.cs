using FastFood.BLL.DTOS;
using FastFood.BLL.Services.Interfaces;
using FastFood.DAL.Data.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Services.Classes
{
    public class OrderService:IOrderService
    {
        private readonly ApplicationDBContext _context;

        public OrderService(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<OrderDTO>> GetOrdersByUserId(string userId)
        {
            var orders = await _context.Orders

                .Where(o => o.ApplicationUserId == userId)
                .OrderByDescending(o => o.OrderDate).ToListAsync();
                

            var ordersDTO = orders.Select(o => new OrderDTO
            {
                Id = o.Id,
                OrderDate = o.OrderDate,
                Status = o.Status.ToString(), 
                TotalPrice = o.TotalPrice,
                Items = o.OrderItems.Select(oi => new OrderItemDTO
                {
                    Id = oi.Id,
                    Name = oi.Name,
                    Quantity = oi.Quantity,
                    Price = oi.Price
                }).ToList()
            }).ToList();

            return ordersDTO;
        }
    }
}
