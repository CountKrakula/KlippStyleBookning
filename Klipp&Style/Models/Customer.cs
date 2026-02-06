public class Customer
{
    public int Id { get; set; }

    // `required` ensures these properties must be assigned when creating a Customer,
    // preventing null values and enforcing that a customer always has a name and phone number.

    public required string Name { get; set; }

    public required string PhoneNumber { get; set; }
}
