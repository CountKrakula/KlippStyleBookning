
using Klipp_Style.Data;
using Klipp_Style.Endpoints;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace Klipp_Style
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddDbContext<KlippStyleDb>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference(options =>
                {
                    options.Theme = ScalarTheme.BluePlanet;
                });
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            BookingEndpoints.RegisterEndpoints(app);

            app.Run();
        }
    }
}
