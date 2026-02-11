using FastFood.BLL.DTOS;
using FastFood.BLL.Services.Interfaces;
using FastFood.DAL.Data.Contexts;
using FastFood.DAL.Data.Repositories.Interfaces;
using FastFood.DAL.Models.ReservationModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Services.Classes
{
    public class ReservationService : IReservationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReservationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<int> CreateReservation(CreateReservationDTO model)
        {
            var reservation = new TableReservation()
            {
                Name = model.CustomerName,
                CustomerPhone = model.Phone,
                CustomerEmail = model.Email,
                NumberOfGuests = model.NumberOfGuests,
                ReservationDateTime = model.ReservationDateTime,
                Notes= model.Notes,
                Description="",
                




            };
           await _unitOfWork.ReservationRepository.Add(reservation);
            return  await _unitOfWork.SaveChangesAsync();
        }
    }
}
