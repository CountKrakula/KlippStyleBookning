using System.ComponentModel.DataAnnotations;

namespace Klipp_Style.DTOs.Booking
{
    public class CreateBookingDto
    {
        public DateTime BookingDateTime { get; set; }

        public string HairDresserName { get; set; }

        [Required]
        public string CustomerName { get; set; }

        [Required]
        public string CustomerPhoneNumber { get; set; }
    }
}
