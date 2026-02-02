namespace Klipp_Style.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public DateTime BookingDateTime { get; set; }

        public int HairDresserId { get; set; }
        public Hairdresser Hairdresser { get; set; }

        public int CustomerId {  get; set; }
        public Customer Customer {  get; set; }

       
    }
}
