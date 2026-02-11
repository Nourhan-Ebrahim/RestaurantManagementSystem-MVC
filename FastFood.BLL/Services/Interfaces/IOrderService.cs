using FastFood.BLL.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Services.Interfaces
{
    public interface IOrderService
    {
        Task<List<OrderDTO>> GetOrdersByUserId(string userId);

    }
}
