
using System.ComponentModel.DataAnnotations;

namespace FastFood.BLL.DTOS
{
   public  class CreateReservationDTO
    {
        [Required(ErrorMessage = "Customer name is required")]
      
        public string CustomerName { get; set; }

        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Please enter a valid phone number")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Number of guests is required")]
        [Range(1, 20, ErrorMessage = "Number of guests must be between 1 and 20")]
        public int NumberOfGuests { get; set; }

        [Required(ErrorMessage = "Reservation date and time is required")]
        [DataType(DataType.DateTime)]
        public DateTime ReservationDateTime { get; set; }
        public string Notes { get; set; }
    }
}
