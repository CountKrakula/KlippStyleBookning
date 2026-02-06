using Klipp_Style.Data;
using Klipp_Style.DTOs.Booking;
using Klipp_Style.Models;
using Microsoft.EntityFrameworkCore;

namespace Klipp_Style.Endpoints
{
    public class BookingEndpoints
    {
        public static void RegisterEndpoints(WebApplication app)
        {
            app.MapGet("/bookings", async (KlippStyleDb context) =>
            {
                var bookings = await context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Hairdresser)
                .ToListAsync();

                if (bookings.Count == 0)
                {
                    return Results.NotFound("No available bookings");
                }
                else
                {
                    return Results.Ok(bookings);
                }
            });

            app.MapGet("/bookingsDTO", async (KlippStyleDb context) =>
            {
                var bookings = await context.Bookings.Select(b => new BookingListDto
                {
                   BookingDateTime = b.BookingDateTime,
                   HairDresserName = b.Hairdresser.Name,
                   CustomerName = b.Customer.Name,
                   CustomerPhoneNumber = b.Customer.PhoneNumber
                }).ToListAsync();

                return Results.Ok(bookings);
            });

            
            app.MapPost("/bookDTO", async (KlippStyleDb context, CreateBookingDto booking) =>
            {
                // Find a customer first, from the database, identified by their phonenumber instead of name 
                
                var customer = await context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == booking.CustomerPhoneNumber);

               if (customer == null)
                {
                    Customer newCustomer = new Customer { Name = booking.CustomerName, PhoneNumber = booking.CustomerPhoneNumber };
                    context.Customers.Add(newCustomer);
                    customer = newCustomer; 
                }

               var hairDresser = await context.Hairdressers.FirstOrDefaultAsync(h => h.Name == booking.HairDresserName);

                if (hairDresser == null)
                {
                    return Results.NotFound($"No hairdresser by that name, {booking.HairDresserName} exists.");
                }

                Booking newBooking = new Booking { BookingDateTime = booking.BookingDateTime, Customer = customer, Hairdresser = hairDresser };

                context.Bookings.Add(newBooking);

                await context.SaveChangesAsync();

                return Results.Created($"/bookDTO/{newBooking.Id}", newBooking);

            });

            app.MapPost("/book", async (KlippStyleDb context, Booking booking) =>
            {
                context.Bookings.Add(booking);

                await context.SaveChangesAsync();

                return Results.Created($"/book/{booking.Id}", booking);
            });

            app.MapDelete("/booking/{id}", async (KlippStyleDb context, int id) =>
            {
                var booking = await context.Bookings.FindAsync(id);

                if (booking == null)
                {
                    return Results.NotFound($"No booking with {id} was found.");
                }

                context.Bookings.Remove(booking);

                await context.SaveChangesAsync();

                return Results.NoContent();
            });


      

        }
    }
}



