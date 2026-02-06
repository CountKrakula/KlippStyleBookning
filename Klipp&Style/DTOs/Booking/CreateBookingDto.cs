using System.ComponentModel.DataAnnotations;

namespace Klipp_Style.DTOs.Booking
{
    public class CreateBookingDto
    {
        public DateTime BookingDateTime { get; set; }

        [Required]
        // `required` forces the property to be set when the object is created,
        // so the compiler prevents null values instead of failing at runtime.
        public required string HairDresserName { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public required string CustomerName { get; set; }

        [Required]
        [RegularExpression(@"^(?:(?:\+46|0046)\s?|0)(?:7\d|[1-9]\d)(?:[\s-]?\d){7,9}$")]
        public required string CustomerPhoneNumber { get; set; }
    }
}
