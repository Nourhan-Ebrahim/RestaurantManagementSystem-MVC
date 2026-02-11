using FastFood.BLL.DTOS;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Services.Interfaces
{
    public interface IReservationService
    {
        Task<int> CreateReservation(CreateReservationDTO model);
    }
}
