using Klipp_Style.Models;
using Microsoft.EntityFrameworkCore;

namespace Klipp_Style.Data
{
    public class KlippStyleDb : DbContext
    {
        public KlippStyleDb(DbContextOptions<KlippStyleDb> options) : base(options) { }

        public DbSet<Hairdresser> Hairdressers { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Hairdresser>().HasData(
                new Hairdresser { Id = 1, Name = "Aldor"},
                new Hairdresser { Id = 2, Name = "Ali"}
                );

            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id = 1, Name = "Emma", PhoneNumber = "070732555" },
                new Customer { Id = 2, Name = "Göran", PhoneNumber = "070722344" }
                );

            modelBuilder.Entity<Booking>().HasData(
                new Booking { Id = 1, BookingDateTime = new DateTime(2026, 2, 2, 14, 30, 0), CustomerId = 1, HairDresserId = 1 },
                new Booking { Id = 2, BookingDateTime = new DateTime(2026, 2, 3, 14, 30, 0), CustomerId = 2, HairDresserId = 2 }
                );
        }
    }
}
