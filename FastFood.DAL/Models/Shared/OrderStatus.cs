using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.DAL.Models.Shared
{
    public enum OrderStatus
    {
        Pending,  
        Preparing,  
        OutForDelivery,
        Delivered,   
        Cancelled
    }
}
