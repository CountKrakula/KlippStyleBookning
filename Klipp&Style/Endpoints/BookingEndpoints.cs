using Klipp_Style.Data;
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
           
            
        }
    }
}



