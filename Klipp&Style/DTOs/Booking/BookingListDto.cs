namespace Klipp_Style.DTOs.Booking
{
    public class BookingListDto
    {
        public DateTime BookingDateTime { get; set; }

        // `required` forces the property to be set when the object is created,
        // so the compiler prevents null values instead of failing at runtime.
        public required string HairDresserName { get; set; }

        public required string CustomerName { get; set; }

        public required string CustomerPhoneNumber { get; set; }
    }
}
