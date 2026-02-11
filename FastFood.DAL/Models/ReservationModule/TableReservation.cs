

using FastFood.DAL.Models.Shared;

namespace FastFood.DAL.Models.ReservationModule
{
    public class TableReservation :BaseEntity
    {
     
        public string CustomerPhone { get; set; }
        public string CustomerEmail { get; set; }
        public int NumberOfGuests { get; set; }
        public DateTime ReservationDateTime { get; set; }
        public string Notes { get; set; }
        public ReservationStatus Status { get; set; } 

    }
}
